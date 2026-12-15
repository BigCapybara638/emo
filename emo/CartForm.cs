namespace emo;

public partial class CartForm : Form
{
    private readonly DataTable basket;

    public CartForm(DataTable basket, bool forCustomer = false)
    {
        InitializeComponent();
        Icon = Ui.Icon;
        this.basket = basket;
        quantity.TextChanged += (_, _) => Ui.CheckQuantity(quantity, tips);
        tips.SetToolTip(back, forCustomer ? "Вернуться к заказам." : "Вернуться в каталог, сохранив корзину.");
        Ui.Hints(this, tips);
        if (forCustomer)
            Text = "Чудо Обувь — Новый заказ";
        customer.DataSource = DBHelper.Query(@"SELECT id, CONCAT(Фамилия,' ',Имя,' ',Отчество) AS ФИО
            FROM Users WHERE @all=1 OR id=@user ORDER BY ФИО", ("@all", forCustomer), ("@user", User.Id));
        customer.SelectedValue = User.Id;
        customer.Enabled = date.Enabled = forCustomer;
        grid.DataBindingComplete += Ui.FormatGrid;
        grid.SelectionChanged += (_, _) => quantity.Value = (int)(Ui.Selected(grid)?["Количество"] ?? 1);
        grid.DataSource = basket;
        date.ValueChanged += (_, _) => RefreshTotal();
        choose.Click += (_, _) => Ui.Open(new MainWindow(basket, date.Value.Date), RefreshTotal);
        FormClosing += (_, e) =>
        {
            if (basket.Rows.Count == 0 || (!forCustomer && DialogResult != DialogResult.Abort))
                return;
            e.Cancel = !Ui.Ask("Отменить заказ и удалить все выбранные позиции?");
            if (!e.Cancel)
                basket.Clear();
        };
        RefreshTotal();
    }

    private void RefreshTotal()
    {
        DBHelper.Reprice(basket, date.Value.Date);
        total.Text = $"Итого: {basket.AsEnumerable().Sum(r => (decimal)r["Сумма"]):N2} ₽";
        confirm.Enabled = remove.Enabled = change.Enabled = quantity.Enabled = basket.Rows.Count > 0;
        quantity.Value = (int)(Ui.Selected(grid)?["Количество"] ?? 1);
    }

    private void ChangeQuantity(object? sender, EventArgs e)
    {
        var row = Ui.Selected(grid)!;
        var stock = DBHelper.Query("SELECT count FROM Stock_items WHERE id=@id", ("@id", row["id"]));
        if (stock.Rows.Count == 0 || quantity.Value > (int)stock.Rows[0][0])
            throw new InvalidOperationException("Недостаточно товара на складе. Уменьшите количество или удалите позицию.");
        row["Количество"] = (int)quantity.Value;
        RefreshTotal();
    }

    private void RemoveItem(object? sender, EventArgs e)
    {
        if (Ui.Ask("Удалить выбранную позицию из корзины?"))
            basket.Rows.Remove(Ui.Selected(grid)!);
        RefreshTotal();
    }

    private void ConfirmOrder(object? sender, EventArgs e)
    {
        RefreshTotal();
        if (!Ui.Ask("Подтвердить заказ? " + total.Text))
            return;
        int id = DBHelper.SaveOrder((int)customer.SelectedValue!, date.Value.Date, basket);
        basket.Clear();
        Ui.Info($"Заказ №{id} оформлен.");
        Close();
    }
}
