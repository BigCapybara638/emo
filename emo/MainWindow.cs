namespace emo;

public partial class MainWindow : Form
{
    public MainWindow(DataTable basket, bool picking = false)
    {
        InitializeComponent();
        void UpdateCount() => (picking ? exit : cart).Text = $"{(picking ? "Назад" : "Корзина")} ({basket.Rows.Count})";
        Icon = Ui.Icon;
        Ui.Photo(logo, "Logo.png");
        userName.Text = User.Name;
        Text = heading.Text = picking ? "Чудо Обувь — Выбор товара" : "Чудо Обувь — Каталог";
        search.Visible = category.Visible = sort.Visible = !User.Guest;
        cart.Visible = !picking && !User.Guest;
        orders.Visible = !picking && User.Staff;
        if (User.Guest)
            top.Height = logo.Bottom + 8;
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
            var products = DBHelper.Products(null, search.Text.Trim(), category.SelectedIndex > 0 ? category.Text : "", sort.SelectedIndex == 1);
            while (list.Controls.Count > 0)
                list.Controls[0].Dispose();
            foreach (DataRow row in products.Rows)
                list.Controls.Add(new ProductCard(row, (_, _) => Ui.Open(new ProductForm((int)row["id"], basket), UpdateCount)));
        }
    }
}
