using System.Data;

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
        orders.DataBindingComplete += (_, _) => Ui.FormatGrid(orders);
        items.DataBindingComplete += (_, _) => Ui.FormatGrid(items);
        orders.SelectionChanged += (_, _) => ShowItems();
        add.Click += (_, _) =>
        {
            Ui.Open(new CartForm(Cart.Create(), true));
            RefreshOrders();
        };
        delete.Click += (_, _) => Delete(false);
        remove.Click += (_, _) => Delete(true);
        save.Click += (_, _) =>
        {
            if (User.Admin && Ui.Selected(orders) is DataRow row)
                DBHelper.ChangeDate((int)row["id"], date.Value.Date);
            RefreshOrders();
        };
        back.Click += (_, _) => Close();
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

    private void ShowItems()
    {
        var row = Ui.Selected(orders);
        save.Enabled = delete.Enabled = remove.Enabled = row != null;
        if (row == null)
        {
            items.DataSource = null;
            return;
        }
        date.Value = (DateTime)row["Дата заказа"];
        items.DataSource = DBHelper.Query(@"SELECT si.id,p.[Наименование товара],m.Производство,s.Размер,
            os.Количество,q.Цена,os.Количество*q.Цена AS Сумма
            FROM Order_stock os JOIN Order_prices q ON q.id_order=os.id_order AND q.id_stock_items=os.id_stock_items
            JOIN Stock_items si ON si.id=os.id_stock_items JOIN Products p ON p.id=si.id_tovar
            JOIN Sizes s ON s.id=si.id_sizes LEFT JOIN Manufactures m ON m.id=p.id_manufactures
            WHERE os.id_order=@id", ("@id", row["id"]));
    }

    private void Delete(bool oneItem)
    {
        if (Ui.Selected(orders) is not DataRow row || (oneItem && !User.Admin))
            return;
        int? stock = oneItem ? Ui.Selected(items)?["id"] as int? : null;
        if (oneItem && stock == null)
        {
            Ui.Warn("Выберите позицию заказа.");
            return;
        }
        if (!Ui.Ask(oneItem ? "Удалить позицию и вернуть пары на склад? Пустой заказ будет удалён." : "Удалить заказ и вернуть все пары на склад?"))
            return;
        DBHelper.DeleteOrder((int)row["id"], stock);
        RefreshOrders();
    }
}
