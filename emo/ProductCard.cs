namespace emo;

public partial class ProductCard : UserControl {
    public ProductCard() => InitializeComponent();

    public ProductCard(DataRow row, EventHandler open) : this() {
        int n = (int)row["Всего"];
        BackColor = n <= 3 ? Color.FromArgb(255, 128, 128) : Color.White;
        Ui.Photo(photo, row["Изображение"].ToString()!);
        title.Text = $"{row["Производство"]} | {row["Наименование товара"]}";
        details.Text = $"Категория: {row["Категория"]}\nКоличество: {(n > 5 ? "много" : "мало")}\nСостав: {row["Состав"]}";
        price.Text = $"{row["Цена"]:N2} ₽";
        Ui.Setup(this, tips);
        Click += open;
        foreach (Control child in Controls)
            child.Click += open;
    }
}
