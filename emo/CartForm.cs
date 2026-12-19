namespace emo;
public partial class CartForm : Form {
    readonly DataTable basket;
    readonly bool forCustomer;
    public CartForm(DataTable basket, bool forCustomer = false) {
        InitializeComponent();
        this.basket = basket;
        this.forCustomer = forCustomer;
        if (forCustomer) Text = "Чудо Обувь — Новый заказ";
        tips.SetToolTip(back, forCustomer ? "Вернуться к заказам." : "Вернуться в каталог, сохранив корзину.");
        customer.DataSource = DBHelper.GetCustomers(forCustomer ? 0 : User.Id);
        customer.SelectedValue = User.Id;
        customer.Enabled = date.Enabled = forCustomer;
        Ui.Setup(this, tips);
        grid.DataSource = basket;
        grid.SelectionChanged += ShowQuantity;
        date.ValueChanged += RefreshTotal;
        choose.Click += ChooseProducts;
        FormClosing += CheckCancellation;
        RefreshTotal();
    }
    void ChooseProducts(object? sender, EventArgs e) {
        using MainWindow catalog = new MainWindow(basket, date.Value.Date);
        catalog.ShowDialog(this);
        RefreshTotal();
    }
    void ShowQuantity(object? sender, EventArgs e) {
        DataRow? item = Ui.Selected(grid);
        quantity.Value = item == null ? 1 : (int)item["Количество"];
    }
    void RefreshTotal(object? sender = null, EventArgs? e = null) {
        DBHelper.Reprice(basket, date.Value.Date);
        decimal sum = 0;
        foreach (DataRow item in basket.Rows) sum += (decimal)item["Сумма"];
        total.Text = $"Итого: {sum:N2} ₽";
        confirm.Enabled = remove.Enabled = basket.Rows.Count > 0;
        change.Enabled = quantity.Enabled = confirm.Enabled;
        ShowQuantity(grid, EventArgs.Empty);
    }
    void RemoveItem(object? sender, EventArgs e) {
        DataRow? item = Ui.Selected(grid);
        if (item == null || !Ui.Ask("Удалить выбранную позицию из корзины?")) return;
        basket.Rows.Remove(item);
        RefreshTotal();
    }
    void ChangeQuantity(object? sender, EventArgs e) {
        DataRow? item = Ui.Selected(grid);
        if (item == null) return;
        int newQuantity = (int)quantity.Value;
        DBHelper.CheckQuantity((int)item["id"], newQuantity);
        item["Количество"] = newQuantity;
        RefreshTotal();
    }
    void ConfirmOrder(object? sender, EventArgs e) {
        RefreshTotal();
        if (!Ui.Ask("Подтвердить заказ? " + total.Text)) return;
        int id = DBHelper.SaveOrder((int)customer.SelectedValue!, date.Value.Date, basket);
        basket.Clear();
        MessageBox.Show($"Заказ №{id} оформлен.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        Close();
    }
    void CheckCancellation(object? sender, FormClosingEventArgs e) {
        if (basket.Rows.Count == 0) return;
        if (!forCustomer && DialogResult != DialogResult.Abort) return;
        e.Cancel = !Ui.Ask("Отменить заказ и удалить все выбранные позиции?");
        if (!e.Cancel) basket.Clear();
    }
}
