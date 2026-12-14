namespace emo;

public partial class OrdersForm : Form
{
    public OrdersForm()
    {
        InitializeComponent();
        Icon = Ui.Icon;
        Ui.Hints(this, tips);
        dateLabel.Visible = date.Visible = save.Visible = remove.Visible = User.Admin;
        if (!User.Admin)
            addPosition.Left = items.Right - addPosition.Width;

        orders.DataBindingComplete += Ui.FormatGrid;
        items.DataBindingComplete += Ui.FormatGrid;
        add.Click += (_, _) => Ui.Open(new CartForm(DBHelper.OrderItems(), true), RefreshOrders);
        addPosition.Click += (_, _) => AddPosition();
        delete.Click += (_, _) => Delete(false);
        remove.Click += (_, _) => Delete(true);
        save.Click += (_, _) =>
        {
            DBHelper.Query("UPDATE Orders_import SET [Дата заказа]=@date WHERE id=@id",
                ("@date", date.Value.Date), ("@id", Ui.Selected(orders)!["id"]));
            RefreshOrders();
        };
        RefreshOrders();
    }

    private void RefreshOrders()
    {
        var selected = Ui.Selected(orders)?["id"];
        orders.DataSource = DBHelper.Orders();
        foreach (DataGridViewRow row in orders.Rows)
            if (Equals(row.Cells["id"].Value, selected))
                orders.CurrentCell = row.Cells["Дата заказа"];
        ShowItems(this, EventArgs.Empty);
    }

    private void ShowItems(object? sender, EventArgs e)
    {
        var row = Ui.Selected(orders);
        save.Enabled = date.Enabled = delete.Enabled = addPosition.Enabled = row != null;
        items.DataSource = row == null ? null : DBHelper.OrderItems((int)row["id"]);
        remove.Enabled = items.Rows.Count > 0;
        itemsTitle.Text = row == null ? "Заказов пока нет" : $"Заказ №{row["id"]}  ·  Итого {row["Итого"]:N2} ₽";
        if (row != null)
            date.Value = (DateTime)row["Дата заказа"];
    }

    private void AddPosition()
    {
        var row = Ui.Selected(orders)!;
        var dateOfOrder = (DateTime)row["Дата заказа"];
        if (User.Admin && date.Value.Date != dateOfOrder.Date)
            throw new InvalidOperationException("Сначала сохраните новую дату заказа или верните прежнюю дату.");
        var selection = DBHelper.OrderItems();
        if (Ui.Open(new MainWindow(selection, dateOfOrder, single: true)) != DialogResult.OK)
            return;
        var item = selection.Rows[0];
        if (!Ui.Ask($"Добавить в заказ №{row["id"]} товар «{item["Наименование товара"]}», размер {item["Размер"]:0.#}, " +
            $"{item["Количество"]} пар на сумму {item["Сумма"]:N2} ₽?"))
            return;
        DBHelper.SaveOrder(null, dateOfOrder, selection, (int)row["id"]);
        RefreshOrders();
    }

    private void Delete(bool oneItem)
    {
        int? stock = oneItem ? (int)Ui.Selected(items)!["id"] : null;
        if (!Ui.Ask(oneItem ? "Удалить позицию и вернуть пары на склад? Пустой заказ будет удалён." : "Удалить заказ и вернуть все пары на склад?"))
            return;
        DBHelper.DeleteOrder((int)Ui.Selected(orders)!["id"], stock);
        RefreshOrders();
    }
}
