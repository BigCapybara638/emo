namespace emo;

public partial class ProductForm : Form
{
    private readonly DataTable basket;
    private readonly DataRow product;

    public ProductForm(int id, DataTable basket, DateTime? orderDate = null)
    {
        InitializeComponent();
        Icon = Ui.Icon;
        this.basket = basket;
        Ui.Hints(this, (size, "Размер и остаток с учётом уже выбранных пар."), (count, "Укажите целое число пар в пределах остатка."),
            (add, "Добавить выбранный размер и количество в заказ."), (close, "Вернуться в каталог."),
            (photo, "Фотография выбранной модели."), (details, "Цена рассчитана на " + (orderDate ?? DateTime.Today).ToString("dd.MM.yyyy")));
        product = DBHelper.Products(id, date: orderDate).AsEnumerable().FirstOrDefault()
            ?? throw new InvalidOperationException("Товар удалён. Вернитесь в каталог и выберите другую модель.");
        Ui.Photo(photo, product["Изображение"].ToString()!);
        var sizes = DBHelper.Query(@"SELECT si.id, s.Размер, si.count AS Доступно FROM Stock_items si
            JOIN Sizes s ON si.id_sizes=s.id WHERE si.id_tovar=@id ORDER BY s.Размер", ("@id", id));
        var range = string.Join(", ", sizes.AsEnumerable().Select(r => $"{r["Размер"]:0.#}"));
        details.Text = $"{product["Производство"]} | {product["Наименование товара"]}\n\nЦена: {product["Цена"]:N2} ₽" +
            ((int)product["Скидка"] > 0 ? "  (скидка 25%)" : "") +
            $"\nКатегория: {product["Категория"]}\nПодкатегория: {product["Подкатегория"]}\nСостав: {product["Состав"]}" +
            $"\nРазмерный ряд: {range}\n\nОписание: {product["Описание"]}";
        lblSize.Visible = size.Visible = lblCount.Visible = count.Visible = add.Visible = !User.Guest;
        sizes.Columns.Add("Выбор", typeof(string));
        foreach (DataRow row in sizes.Rows)
        {
            int remaining = (int)row["Доступно"] - (int)(basket.Rows.Find(row["id"])?["Количество"] ?? 0);
            row["Доступно"] = remaining;
            row["Выбор"] = $"{row["Размер"]:0.#} (осталось {remaining})";
        }
        sizes.DefaultView.RowFilter = "Доступно > 0";
        size.SelectedIndexChanged += (_, _) => count.Maximum = size.SelectedItem is DataRowView r ? (int)r["Доступно"] : 1;
        size.DataSource = sizes.DefaultView;
        count.Enabled = add.Enabled = sizes.DefaultView.Count > 0;
        if (!add.Enabled)
            add.Text = "Нет доступных размеров";
    }

    private void AddItem(object? sender, EventArgs e)
    {
        if (User.Guest || size.SelectedItem is not DataRowView selected)
            return;
        int qty = (int)count.Value;
        var row = basket.Rows.Find(selected["id"]);
        if (row == null)
            basket.Rows.Add(selected["id"], product["Наименование товара"], product["Производство"],
                selected["Размер"], qty, product["Цена"], product["Скидка"]);
        else if (!row["Цена"].Equals(product["Цена"]) || !row["Скидка"].Equals(product["Скидка"]))
            throw new InvalidOperationException("Цена изменилась. Удалите прежнюю позицию из корзины и добавьте её заново.");
        else
            row["Количество"] = (int)row["Количество"] + qty;
        DialogResult = DialogResult.OK;
    }
}
