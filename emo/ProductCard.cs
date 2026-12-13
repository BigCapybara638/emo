using System.Data;

namespace emo;

public partial class ProductCard : UserControl
{
    public ProductCard() => InitializeComponent();

    public ProductCard(DataRow row, EventHandler open) : this()
    {
        int n = (int)row["Всего"];
        if (n <= 3)
            BackColor = Color.FromArgb(255, 128, 128);
        photo.Image = Ui.Photo(row["Изображение"].ToString()!);
        Disposed += (_, _) => photo.Image.Dispose();
        title.Text = $"{row["Производство"]} | {row["Наименование товара"]}";
        details.Text = $"Категория: {row["Категория"]}\nКоличество: {(n > 5 ? "много" : "мало")}\nСостав: {row["Состав"]}";
        price.Text = $"{row["Цена"]:N2} ₽";
        oldPrice.Text = (int)row["Скидка"] > 0 ? $"{row["Прайс"]:N2} ₽" : "";
        Click += open;
        foreach (Control child in Controls)
            child.Click += open;
    }
}
