namespace emo;
public partial class ProductCard : UserControl {
    public string Category { get; } = "";
    public string SearchText { get; } = "";
    public int ProductId { get; }
    public ProductCard() { InitializeComponent(); }
    public ProductCard(DataRow row, EventHandler open) : this() {
        Category = (string)row["Категория"];
        SearchText = $"{row["Наименование товара"]}\n{row["Описание"]}";
        ProductId = (int)row["id"];
        int stock = (int)row["Всего"];
        string availability = stock > 5 ? "много" : "мало";
        BackColor = stock <= 3 ? Color.FromArgb(255, 128, 128) : Color.White;
        Ui.Photo(photo, row["Изображение"].ToString()!);
        title.Text = $"{row["Производство"]} | {row["Наименование товара"]}";
        details.Text = $"Категория: {row["Категория"]}\nКоличество: {availability}\nСостав: {row["Состав"]}";
        price.Text = $"{row["Цена"]:N2} ₽";
        Ui.Setup(this, tips);
        Click += open;
        foreach (Control child in Controls) child.Click += ClickInsideCard;
    }
    void ClickInsideCard(object? sender, EventArgs e) { OnClick(e); }
}
