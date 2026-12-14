namespace emo;

public partial class OrdersForm : Form
{
    public OrdersForm()
    {
        InitializeComponent();
        Icon = Ui.Icon;
        if (!User.Staff)
            throw new InvalidOperationException("Список заказов доступен менеджеру и администратору.");
        dateLabel.Visible = date.Visible = save.Visible = remove.Visible = User.Admin;
        if (!User.Admin)
            addPosition.Left = items.Right - addPosition.Width;
        Ui.Hints(this, (orders, "Выберите заказ, чтобы увидеть его состав ниже."),
            (items, "Цена за пару и сумма рассчитаны на дату выбранного заказа."),
            (add, "Создать новый заказ для клиента."), (delete, "Удалить заказ и вернуть все пары на склад."),
            (addPosition, "Выбрать в каталоге модель, размер и количество для текущего заказа."),
            (remove, "Вернуть выбранную позицию на склад."), (date, "Новая дата выбранного заказа."),
            (save, "Сохранить дату и пересчитать цены и суммы заказов."), (back, "Вернуться в каталог."));
        orders.DataBindingComplete += Ui.FormatGrid;
        items.DataBindingComplete += Ui.FormatGrid;
        add.Click += (_, _) => Ui.Open(new CartForm(DBHelper.OrderItems(), true), RefreshOrders);
        addPosition.Click += (_, _) => AddPosition();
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
        if (!User.Staff || Ui.Selected(orders) is not DataRow row)
            return;
        var dateOfOrder = (DateTime)row["Дата заказа"];
        if (User.Admin && date.Value.Date != dateOfOrder.Date)
            throw new InvalidOperationException("Сначала сохраните новую дату заказа или верните прежнюю дату.");
        var selection = DBHelper.OrderItems();
        using var catalog = new MainWindow(selection, true, dateOfOrder, true);
        if (catalog.ShowDialog(this) != DialogResult.OK)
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
