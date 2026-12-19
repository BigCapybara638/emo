namespace emo;
public partial class ProductForm : Form {
    readonly DataTable basket;
    readonly DataRow product;
    public ProductForm(int id, DataTable basket, DateTime? orderDate = null) {
        InitializeComponent();
        this.basket = basket;
        DateTime priceDate = orderDate ?? DateTime.Today;
        tips.SetToolTip(details, $"Цена на {priceDate:dd.MM.yyyy}");
        Ui.Setup(this, tips);
        product = DBHelper.Products(id, date: priceDate).Rows[0];
        DataTable sizes = DBHelper.GetSizes(id);
        ShowProduct(sizes);
        ShowAvailableSizes(sizes);
    }
    void ShowProduct(DataTable sizes) {
        Ui.Photo(photo, product["Изображение"].ToString()!);
        List<string> allSizes = new List<string>();
        foreach (DataRow row in sizes.Rows)
            allSizes.Add($"{row["Размер"]:0.#}");
        string price = $"{product["Цена"]:N2} ₽";
        if ((decimal)product["Цена"] < (decimal)product["Прайс"]) price += "  (скидка 25%)";
        details.Text = $"{product["Производство"]} | {product["Наименование товара"]}\n\n";
        details.Text += $"Цена: {price}\n";
        details.Text += $"Категория: {product["Категория"]}\n";
        details.Text += $"Подкатегория: {product["Подкатегория"]}\n";
        details.Text += $"Состав: {product["Состав"]}\n";
        details.Text += $"Размерный ряд: {string.Join(", ", allSizes)}\n\n";
        details.Text += $"Описание: {product["Описание"]}";
    }
    void ShowAvailableSizes(DataTable sizes) {
        lblSize.Visible = size.Visible = !User.IsGuest();
        lblCount.Visible = count.Visible = add.Visible = !User.IsGuest();
        foreach (DataRow row in sizes.Rows) {
            DataRow? item = basket.Rows.Find(row["id"]);
            if (item != null) row["Доступно"] = (int)row["Доступно"] - (int)item["Количество"];
        }
        sizes.DefaultView.RowFilter = "Доступно > 0";
        size.SelectedValueChanged += UpdateLimit;
        size.DataSource = sizes.DefaultView;
        if (sizes.DefaultView.Count == 0) {
            count.Enabled = add.Enabled = false;
            add.Text = "Нет доступных размеров";
        }
    }
    void UpdateLimit(object? sender, EventArgs e) {
        if (size.SelectedItem is DataRowView selected) count.Maximum = (int)selected["Доступно"];
    }
    void AddItem(object? sender, EventArgs e) {
        if (size.SelectedItem is not DataRowView selected) return;
        int stockId = (int)selected["id"];
        int quantity = (int)count.Value;
        DataRow? item = basket.Rows.Find(stockId);
        if (item == null) {
            basket.Rows.Add(stockId, product["Наименование товара"], product["Производство"],
                selected["Размер"], quantity, product["Цена"]);
        } else {
            item["Количество"] = (int)item["Количество"] + quantity;
        }
        DialogResult = DialogResult.OK;
    }
}
