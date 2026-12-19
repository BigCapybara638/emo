namespace emo;
public partial class OrdersForm : Form {
    public OrdersForm() {
        InitializeComponent();
        Ui.Setup(this, tips);
        dateLabel.Visible = date.Visible = User.IsAdmin();
        save.Visible = remove.Visible = User.IsAdmin();
        if (!User.IsAdmin()) addPosition.Left = items.Right - addPosition.Width;
        add.Click += CreateOrder;
        save.Click += SaveDate;
        RefreshOrders();
    }
    void RefreshOrders() {
        object? selectedId = Ui.Selected(orders)?["id"];
        DataTable data = DBHelper.Orders();
        orders.SelectionChanged -= ShowItems;
        orders.DataSource = data;
        foreach (DataGridViewRow row in orders.Rows) {
            if (!Equals(row.Cells["id"].Value, selectedId)) continue;
            orders.CurrentCell = row.Cells["Дата заказа"];
            break;
        }
        orders.SelectionChanged += ShowItems;
        ShowItems(orders, EventArgs.Empty);
    }
    void ShowItems(object? sender, EventArgs e) {
        DataRow? order = Ui.Selected(orders);
        save.Enabled = date.Enabled = order != null;
        delete.Enabled = addPosition.Enabled = order != null;
        if (order == null) {
            items.DataSource = null;
            remove.Enabled = false;
            itemsTitle.Text = "Заказов пока нет";
            return;
        }
        int orderId = (int)order["id"];
        items.DataSource = DBHelper.OrderItems(orderId);
        remove.Enabled = items.Rows.Count > 0;
        itemsTitle.Text = $"Заказ №{orderId}  ·  Итого {order["Итого"]:N2} ₽";
        date.Value = (DateTime)order["Дата заказа"];
    }
    void CreateOrder(object? sender, EventArgs e) {
        using CartForm form = new CartForm(DBHelper.CreateBasket(), forCustomer: true);
        form.ShowDialog(this);
        RefreshOrders();
    }
    void SaveDate(object? sender, EventArgs e) {
        DataRow? order = Ui.Selected(orders);
        if (order == null) return;
        DBHelper.ChangeOrderDate((int)order["id"], date.Value.Date);
        RefreshOrders();
    }
    void AddPosition(object? sender, EventArgs e) {
        DataRow? order = Ui.Selected(orders);
        if (order == null) return;
        int orderId = (int)order["id"];
        DateTime orderDate = (DateTime)order["Дата заказа"];
        if (User.IsAdmin() && date.Value.Date != orderDate.Date)
            throw new InvalidOperationException("Сначала сохраните новую дату заказа или верните прежнюю дату.");
        DataTable selection = DBHelper.CreateBasket();
        using MainWindow catalog = new MainWindow(selection, orderDate, single: true);
        if (catalog.ShowDialog(this) != DialogResult.OK) return;
        decimal sum = (decimal)selection.Rows[0]["Сумма"];
        if (!Ui.Ask($"Добавить выбранную позицию в заказ №{orderId} на сумму {sum:N2} ₽?")) return;
        DBHelper.SaveOrder(null, orderDate, selection, orderId);
        RefreshOrders();
    }
    void DeletePosition(object? sender, EventArgs e) {
        DataRow? order = Ui.Selected(orders);
        DataRow? item = Ui.Selected(items);
        if (order == null || item == null) return;
        if (!Ui.Ask("Удалить позицию и вернуть пары на склад? Пустой заказ будет удалён.")) return;
        DBHelper.DeleteOrder((int)order["id"], (int)item["id"]);
        RefreshOrders();
    }
    void DeleteOrder(object? sender, EventArgs e) {
        DataRow? order = Ui.Selected(orders);
        if (order == null) return;
        if (!Ui.Ask("Удалить заказ и вернуть все пары на склад?")) return;
        DBHelper.DeleteOrder((int)order["id"]);
        RefreshOrders();
    }
}
