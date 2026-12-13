using System.Data;

namespace emo;

public partial class ProductForm : Form
{
    private readonly DataTable basket;
    private readonly DataRow product;

    public ProductForm(int id, DataTable basket)
    {
        InitializeComponent();
        Icon = Ui.Icon;
        this.basket = basket;
        product = DBHelper.Products(id).AsEnumerable().FirstOrDefault()
            ?? throw new InvalidOperationException("Товар удалён. Вернитесь в каталог и выберите другую модель.");
        photo.Image = Ui.Photo(product["Изображение"].ToString()!);
        Disposed += (_, _) => photo.Image.Dispose();
        close.Click += (_, _) => Close();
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
        size.DisplayMember = "Выбор";
        size.SelectedIndexChanged += (_, _) => count.Maximum = size.SelectedItem is DataRowView r ? (int)r["Доступно"] : 1;
        size.DataSource = sizes.DefaultView;
        count.Enabled = add.Enabled = sizes.DefaultView.Count > 0;
        if (!add.Enabled)
            add.Text = "Нет доступных размеров";
        count.Validating += Ui.ValidateQuantity;
        add.Click += (_, _) => AddItem();
    }

    private void AddItem()
    {
        if (User.Guest || size.SelectedItem is not DataRowView selected)
            return;
        int qty = (int)count.Value;
        var row = basket.Rows.Find(selected["id"]);
        if (row == null)
            basket.Rows.Add(selected["id"], product["Наименование товара"], product["Производство"],
                selected["Размер"], qty, product["Цена"], product["Скидка"]);
        else if (!row["Цена"].Equals(product["Цена"]) || !row["Скидка"].Equals(product["Скидка"]))
        {
            Ui.Warn("Цена изменилась. Удалите прежнюю позицию из корзины и добавьте её заново.");
            return;
        }
        else
            row["Количество"] = (int)row["Количество"] + qty;
        DialogResult = DialogResult.OK;
    }
}
