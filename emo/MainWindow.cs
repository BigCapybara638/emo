namespace emo;

public partial class MainWindow : Form
{
    public MainWindow(DataTable basket, bool picking = false, DateTime? orderDate = null, bool single = false)
    {
        InitializeComponent();
        void UpdateCount() => cart.Text = $"Корзина ({basket.Rows.Count})";
        if (picking)
            exit.Text = "Назад";
        Icon = Ui.Icon;
        Ui.Photo(logo, "Logo.png");
        userName.Text = User.Name;
        Text = heading.Text = picking ? "Чудо Обувь — Выбор товара" : "Чудо Обувь — Каталог";
        Ui.Hints(this, (search, "Поиск по наименованию и описанию при вводе."),
            (category, "Ограничить каталог категорией. «Все категории» сбрасывает фильтр."),
            (sort, "Сортировать по цене с учётом скидки."), (cart, "Изменить количество, удалить позицию или подтвердить заказ."),
            (orders, "Открыть заказы и их состав."), (exit, picking ? "Вернуться к заказу." : "Вернуться к окну входа."));
        if (orderDate.HasValue)
            heading.Text = $"Выбор товара на {orderDate:dd.MM.yyyy}";
        cart.Visible = !picking && !User.Guest;
        orders.Visible = !picking && User.Staff;
        if (!picking)
            FormClosing += (_, e) => e.Cancel = basket.Rows.Count > 0 && !Ui.Ask("Выйти? Товары из корзины будут удалены.");
        foreach (DataRow row in DBHelper.Query("SELECT Категория FROM Categories ORDER BY Категория").Rows)
            category.Items.Add(row[0]);
        category.SelectedIndex = sort.SelectedIndex = 0;
        search.TextChanged += (_, _) => Reload();
        category.SelectedIndexChanged += (_, _) => Reload();
        sort.SelectedIndexChanged += (_, _) => Reload();
        Reload();
        cart.Click += (_, _) => Ui.Open(new CartForm(basket), Reload);
        orders.Click += (_, _) => Ui.Open(new OrdersForm(), Reload);

        void Reload()
        {
            UpdateCount();
            var products = DBHelper.Products(null, search.Text.Trim(), category.SelectedIndex > 0 ? category.Text : "", sort.SelectedIndex == 1, orderDate);
            while (list.Controls.Count > 0)
                list.Controls[0].Dispose();
            foreach (DataRow row in products.Rows)
                list.Controls.Add(new ProductCard(row, (_, _) =>
                {
                    using var card = new ProductForm((int)row["id"], basket, orderDate);
                    if (card.ShowDialog(this) != DialogResult.OK)
                        return;
                    if (single)
                        DialogResult = DialogResult.OK;
                    else if (picking)
                        exit.Text = $"Назад ({basket.Rows.Count})";
                    else
                        UpdateCount();
                }));
        }
    }
}
