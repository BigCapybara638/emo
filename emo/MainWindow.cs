namespace emo;

public partial class MainWindow : Form
{
    public MainWindow(DataTable basket, DateTime? orderDate = null, bool single = false)
    {
        InitializeComponent();
        bool picking = orderDate.HasValue;
        var counter = picking ? exit : cart;
        string label = picking ? "Назад" : "Корзина";
        void UpdateCount() => counter.Text = $"{label} ({basket.Rows.Count})";

        Icon = Ui.Icon;
        Ui.Photo(logo, "Logo.png");
        userName.Text = User.Name;
        Text = heading.Text = picking ? $"Чудо Обувь — Выбор на {orderDate:dd.MM.yyyy}" : "Чудо Обувь — Каталог";
        tips.SetToolTip(exit, picking ? "Вернуться к заказу." : "Вернуться к окну входа.");
        Ui.Hints(this, tips);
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
        cart.Click += (_, _) => Ui.Open(new CartForm(basket), Reload);
        orders.Click += (_, _) => Ui.Open(new OrdersForm(), Reload);
        Reload();

        void Reload()
        {
            UpdateCount();
            string filter = category.SelectedIndex == 0 ? "" : category.Text;
            var products = DBHelper.Products(null, search.Text.Trim(), filter, sort.SelectedIndex == 1, orderDate);
            while (list.Controls.Count > 0)
                list.Controls[0].Dispose();
            foreach (DataRow row in products.Rows)
                list.Controls.Add(new ProductCard(row, (_, _) =>
                {
                    var result = Ui.Open(new ProductForm((int)row["id"], basket, orderDate));
                    if (single && result == DialogResult.OK)
                        DialogResult = DialogResult.OK;
                    UpdateCount();
                }));
        }
    }
}
