namespace emo;

public partial class OrdersForm : Form
{
    public OrdersForm()
    {
        InitializeComponent();
        Icon = Ui.Icon;
        if (!User.Staff)
            throw new InvalidOperationException("Список заказов доступен менеджеру и администратору.");
        date.Visible = save.Visible = remove.Visible = User.Admin;
        orders.DataBindingComplete += Ui.FormatGrid;
        items.DataBindingComplete += Ui.FormatGrid;
        add.Click += (_, _) => Ui.Open(new CartForm(DBHelper.OrderItems(), true), RefreshOrders);
        delete.Click += (_, _) => Delete(false);
        remove.Click += (_, _) => Delete(true);
        save.Click += (_, _) =>
        {
            if (User.Admin && Ui.Selected(orders) is DataRow row)
                DBHelper.Query(@"UPDATE Orders_import SET [Дата заказа]=@date WHERE id=@id;
                    IF @@ROWCOUNT=0 THROW 50003, N'Заказ удалён. Обновите список.', 1;",
                    ("@date", date.Value.Date), ("@id", row["id"]));
            RefreshOrders();
        };
        RefreshOrders();
    }

    private void RefreshOrders()
    {
        orders.DataSource = DBHelper.Query(@"SELECT o.id, o.[Дата заказа],
            CONCAT(u.Фамилия,' ',u.Имя,' ',u.Отчество) AS [ФИО клиента],
            ISNULL(SUM(os.Количество*q.Цена),0) AS Итого
            FROM Orders_import o JOIN Users u ON u.id=o.id_user
            LEFT JOIN Order_stock os ON os.id_order=o.id
            LEFT JOIN Order_prices q ON q.id_order=o.id AND q.id_stock_items=os.id_stock_items
            GROUP BY o.id,o.[Дата заказа],u.Фамилия,u.Имя,u.Отчество ORDER BY o.[Дата заказа] DESC,o.id DESC");
    }

    private void ShowItems(object? sender, EventArgs e)
    {
        var row = Ui.Selected(orders);
        save.Enabled = delete.Enabled = remove.Enabled = row != null;
        items.DataSource = row == null ? null : DBHelper.OrderItems((int)row["id"]);
        if (row != null)
            date.Value = (DateTime)row["Дата заказа"];
    }

    private void Delete(bool oneItem)
    {
        if (Ui.Selected(orders) is not DataRow row || (oneItem && !User.Admin))
            return;
        int? stock = oneItem ? Ui.Selected(items)?["id"] as int? : null;
        if (oneItem && stock == null)
            throw new InvalidOperationException("Выберите позицию заказа.");
        if (!Ui.Ask(oneItem ? "Удалить позицию и вернуть пары на склад? Пустой заказ будет удалён." : "Удалить заказ и вернуть все пары на склад?"))
            return;
        DBHelper.DeleteOrder((int)row["id"], stock);
        RefreshOrders();
    }
}
