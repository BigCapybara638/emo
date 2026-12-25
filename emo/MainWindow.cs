namespace emo;
public partial class MainWindow : Form {
    DataTable basket;
    DataTable basket1;
    DateTime? orderDate;
    DateTime? orderDate1;
    bool single;
    bool single1;

    public MainWindow(DataTable basket, DateTime? orderDate = null, bool single = false) {
        InitializeComponent();
        this.basket = basket;
        this.orderDate = orderDate;
        this.single = single;
        Ui.Photo(logo, "Logo.png");
        userName.Text = User.Name;
        cart.Visible = !User.IsGuest() && orderDate == null;
        orders.Visible = User.IsStaff() && orderDate == null;
        tips.SetToolTip(exit, "Вернуться к окну входа.");
        if (orderDate != null) {
            heading.Text = Text = $"Чудо Обувь — Выбор на {orderDate:dd.MM.yyyy}";
            exit.Text = "Назад";
            tips.SetToolTip(exit, "Вернуться к заказу.");
        } else FormClosing += ConfirmExit;
        Ui.Setup(this, tips);
        foreach (DataRow row in DBHelper.Query("SELECT Категория FROM Categories ORDER BY Категория").Rows)
            category.Items.Add(row["Категория"]);
        category.SelectedIndex = 0;
        sort.SelectedIndex = 0;
        search.TextChanged += FilterChanged;
        category.SelectedIndexChanged += FilterChanged;
        sort.SelectedIndexChanged += FilterChanged;
        cart.Click += OpenCart;
        orders.Click += OpenOrders;
        Reload();
    }

    public MainWindow(DataTable basket, DateTime? orderDate = null, bool single = false) {
    
    }

    void Reload() {
        DataTable products = DBHelper.Products(descending: sort.SelectedIndex == 1, date: orderDate);
        list.SuspendLayout();
        while (list.Controls.Count > 0) list.Controls[0].Dispose();
        foreach (DataRow row in products.Rows)
            list.Controls.Add(new ProductCard(row, OpenProduct));
        FilterChanged(this, EventArgs.Empty);
        list.ResumeLayout();
        cart.Text = $"Корзина ({basket.Rows.Count})";
    }

    // Цены уже отсортированы. При смене направления переворачиваем список.
    void FilterChanged(object? sender, EventArgs e) {
        string text = search.Text.Trim();
        list.SuspendLayout();
        if (sender == sort) {
            for (int i = 1; i < list.Controls.Count; i++)
                list.Controls[i].BringToFront();
        }
        foreach (ProductCard card in list.Controls) {
            bool categoryFits = category.SelectedIndex == 0 || card.Category == category.Text;
            card.Visible = categoryFits && card.SearchText.Contains(text, StringComparison.CurrentCultureIgnoreCase);
        }
        list.ResumeLayout();
    }
    void OpenProduct(object? sender, EventArgs e) {
        ProductCard card = (ProductCard)sender!;
        using ProductForm form = new ProductForm(card.ProductId, basket, orderDate);
        DialogResult result = form.ShowDialog(this);
        cart.Text = $"Корзина ({basket.Rows.Count})";
        if (single && result == DialogResult.OK) DialogResult = DialogResult.OK;
    }
    void OpenCart(object? sender, EventArgs e) {
        using CartForm form = new CartForm(basket);
        form.ShowDialog(this);
        Reload();
    }
    void OpenOrders(object? sender, EventArgs e) {
        using OrdersForm form = new OrdersForm();
        form.ShowDialog(this);
        Reload();
    }
    void ConfirmExit(object? sender, FormClosingEventArgs e) {
        if (basket.Rows.Count > 0) e.Cancel = !Ui.Ask("Выйти? Товары из корзины будут удалены.");
    }
}
