using System.Data;

namespace emo;

public partial class CartForm : Form
{
    private readonly DataTable basket;

    public CartForm(DataTable basket, bool forCustomer = false)
    {
        InitializeComponent();
        Icon = Ui.Icon;
        this.basket = basket;
        if (User.Guest || (forCustomer && !User.Staff))
            throw new InvalidOperationException("Войдите под учётной записью с правом оформления заказа.");
        if (forCustomer)
            Text = "Чудо Обувь — Новый заказ";
        customer.DisplayMember = "ФИО";
        customer.ValueMember = "id";
        customer.DataSource = DBHelper.Query(@"SELECT id, CONCAT(Фамилия,' ',Имя,' ',Отчество) AS ФИО
            FROM Users WHERE @all=1 OR id=@user ORDER BY ФИО", ("@all", forCustomer), ("@user", User.Id));
        customer.SelectedValue = User.Id;
        customer.Enabled = date.Enabled = forCustomer;
        grid.DataBindingComplete += (_, _) => Ui.FormatGrid(grid);
        grid.SelectionChanged += (_, _) => quantity.Value = (int)(Ui.Selected(grid)?["Количество"] ?? 1);
        grid.DataSource = basket;
        quantity.Validating += Ui.ValidateQuantity;
        change.Click += (_, _) => ChangeQuantity();
        remove.Click += (_, _) => RemoveItem();
        choose.Click += (_, _) =>
        {
            Ui.Open(new MainWindow(basket, true));
            RefreshTotal();
        };
        confirm.Click += (_, _) => ConfirmOrder();
        cancel.Click += (_, _) =>
        {
            if (basket.Rows.Count > 0 && !Ui.Ask("Отменить заказ и удалить все выбранные позиции?"))
                return;
            basket.Clear();
            Close();
        };
        back.Click += (_, _) => Close();
        if (forCustomer)
            FormClosing += (_, e) => e.Cancel = basket.Rows.Count > 0 && !Ui.Ask("Отменить новый заказ? Выбранные позиции будут потеряны.");
        RefreshTotal();
    }

    private void RefreshTotal()
    {
        total.Text = $"Итого: {basket.AsEnumerable().Sum(r => (decimal)r["Сумма"]):N2} ₽";
        confirm.Enabled = remove.Enabled = change.Enabled = quantity.Enabled = basket.Rows.Count > 0;
        quantity.Value = (int)(Ui.Selected(grid)?["Количество"] ?? 1);
    }

    private void ChangeQuantity()
    {
        if (Ui.Selected(grid) is not DataRow row)
            return;
        var stock = DBHelper.Query("SELECT count FROM Stock_items WHERE id=@id", ("@id", row["id"]));
        if (stock.Rows.Count == 0 || quantity.Value > (int)stock.Rows[0][0])
        {
            Ui.Warn("Недостаточно товара на складе. Уменьшите количество или удалите позицию.");
            return;
        }
        row["Количество"] = (int)quantity.Value;
        RefreshTotal();
    }

    private void RemoveItem()
    {
        if (Ui.Selected(grid) is DataRow row && Ui.Ask("Удалить выбранную позицию из корзины?"))
            basket.Rows.Remove(row);
        RefreshTotal();
    }

    private void ConfirmOrder()
    {
        if (customer.SelectedValue is not int userId)
        {
            Ui.Warn("Выберите клиента из списка.");
            return;
        }
        if (!Ui.Ask("Подтвердить заказ? " + total.Text))
            return;
        int id = DBHelper.SaveOrder(userId, date.Value.Date, basket);
        basket.Clear();
        Ui.Info($"Заказ №{id} оформлен.");
        Close();
    }
}
