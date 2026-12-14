namespace emo;

public partial class ProductCard : UserControl
{
    public ProductCard() => InitializeComponent();

    public ProductCard(DataRow row, EventHandler open) : this()
    {
        int n = (int)row["Всего"];
        if (n <= 3)
            BackColor = Color.FromArgb(255, 128, 128);
        Ui.Photo(photo, row["Изображение"].ToString()!);
        title.Text = $"{row["Производство"]} | {row["Наименование товара"]}";
        details.Text = $"Категория: {row["Категория"]}\nКоличество: {(n > 5 ? "много" : "мало")}\nСостав: {row["Состав"]}";
        price.Text = $"{row["Цена"]:N2} ₽";
        bool discount = (decimal)row["Цена"] < (decimal)row["Прайс"];
        oldPrice.Text = discount ? $"{row["Прайс"]:N2} ₽" : "";
        tips.SetToolTip(price, discount ? "Скидка 25%. В прошлом месяце заказов модели не было." : "Цена без скидки.");
        Ui.Hints(this, tips);
        Click += open;
        foreach (Control child in Controls)
            child.Click += open;
    }
}
