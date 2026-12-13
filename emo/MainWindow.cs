using System.Data;

namespace emo;

public partial class MainWindow : Form
{
    private readonly DataTable basket;

    public MainWindow(DataTable basket, bool picking = false)
    {
        InitializeComponent();
        this.basket = basket;
        Icon = Ui.Icon;
        logo.Image = Ui.Photo("Logo.png");
        Disposed += (_, _) => logo.Image.Dispose();
        userName.Text = User.Name;
        if (picking)
            Text = heading.Text = "Чудо Обувь — Выбор товара";
        exit.Text = picking ? "Назад" : "Выйти";
        exit.Click += (_, _) => Close();
        search.Visible = category.Visible = sort.Visible = !User.Guest;
        cart.Visible = !picking && !User.Guest;
        orders.Visible = !picking && User.Staff;
        if (User.Guest)
            top.Height = 90;
        if (!picking)
            FormClosing += (_, e) => e.Cancel = basket.Rows.Count > 0 && !Ui.Ask("Выйти? Товары из корзины будут удалены.");
        category.Items.Add("Все категории");
        foreach (DataRow row in DBHelper.Query("SELECT Категория FROM Categories ORDER BY Категория").Rows)
            category.Items.Add(row[0]);
        sort.Items.AddRange(["Цена по возрастанию", "Цена по убыванию"]);
        category.SelectedIndex = sort.SelectedIndex = 0;
        search.TextChanged += RefreshList;
        category.SelectedIndexChanged += RefreshList;
        sort.SelectedIndexChanged += RefreshList;
        cart.Click += (_, _) => OpenAndRefresh(new CartForm(basket));
        orders.Click += (_, _) => OpenAndRefresh(new OrdersForm());
        RefreshList();
    }

    private void OpenAndRefresh(Form form)
    {
        Ui.Open(form);
        RefreshList();
    }

    private void RefreshList(object? sender = null, EventArgs? e = null)
    {
        cart.Text = basket.Rows.Count == 0 ? "Корзина" : $"Корзина ({basket.Rows.Count})";
        var products = DBHelper.Products(null, search.Text.Trim(), category.SelectedIndex > 0 ? category.Text : "", sort.SelectedIndex == 1);
        list.SuspendLayout();
        try
        {
            while (list.Controls.Count > 0)
                list.Controls[0].Dispose();
            foreach (DataRow row in products.Rows)
                list.Controls.Add(new ProductCard(row, (_, _) => OpenProduct((int)row["id"])));
        }
        finally
        {
            list.ResumeLayout();
        }
    }

    private void OpenProduct(int id)
    {
        using var card = new ProductForm(id, basket);
        if (card.ShowDialog(this) != DialogResult.OK)
            return;
        cart.Text = $"Корзина ({basket.Rows.Count})";
        if (!cart.Visible)
            exit.Text = $"Назад ({basket.Rows.Count})";
    }
}
