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
        count.TextChanged += (_, _) => Ui.CheckQuantity(count, tips);
        tips.SetToolTip(details, $"Цена на {orderDate ?? DateTime.Today:dd.MM.yyyy}");
        Ui.Hints(this, tips);
        product = DBHelper.Products(id, date: orderDate).Rows[0];
        Ui.Photo(photo, product["Изображение"].ToString()!);
        var sizes = DBHelper.Query(@"SELECT si.id, s.Размер, si.count AS Доступно FROM Stock_items si
            JOIN Sizes s ON si.id_sizes=s.id WHERE si.id_tovar=@id ORDER BY s.Размер", ("@id", id));
        var range = string.Join(", ", sizes.AsEnumerable().Select(r => $"{r["Размер"]:0.#}"));
        details.Text = $"{product["Производство"]} | {product["Наименование товара"]}\n\nЦена: {product["Цена"]:N2} ₽" +
            ((decimal)product["Цена"] < (decimal)product["Прайс"] ? "  (скидка 25%)" : "") +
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
        var selected = (DataRowView)size.SelectedItem!;
        int qty = (int)count.Value;
        var row = basket.Rows.Find(selected["id"]);
        if (row == null)
            basket.Rows.Add(selected["id"], product["Наименование товара"], product["Производство"],
                selected["Размер"], qty, product["Цена"]);
        else
            row["Количество"] = (int)row["Количество"] + qty;
        DialogResult = DialogResult.OK;
    }
}
