using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace emo;

public partial class MainWindow : Window
{
    private readonly List<CartItem> cart = [];
    private bool choosing;
    private List<Product> products = [];
    private Product product = new();
    private OrderDraft order = new();
    private int userId, role;
    private List<CartItem> SelectedItems => choosing ? order.Items : cart;
    private bool Staff => role is 1 or 2;
    private bool Admin => role == 1;
    private bool Guest => userId == 0;

    private readonly DBHelper db = new();

    public MainWindow()
    {
        InitializeComponent();
        Closed += (_, _) => db.Dispose();
    }

    private static bool Confirm(string text) => MessageBox.Show(text, "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;

    internal void StartSession(LoginWindow login)
    {
        userId = login.UserId;
        role = login.UserRole;
        UserName.Text = login.UserFIO;
        ShowCatalog(false);
    }

    private void BackClick(object sender, RoutedEventArgs e) => Back();

    private void Back()
    {
        switch (Pages.SelectedIndex)
        {
            case 0 when choosing:
                ShowOrder(order);
                break;
            case 1:
                ShowCatalog(choosing);
                break;
            case 2:
            case 3 when order.FromCart:
                ShowCatalog(false);
                break;
            case 3:
                if (order.Id != null || order.Items.Count == 0 || Confirm("Отменить новый заказ?"))
                    ShowOrders();
                break;
        }
    }

    private void Page(int index, string title)
    {
        Pages.SelectedIndex = index;
        PageTitle.Text = title;
        Title = $"Чудо Обувь — {title}";
        BackButton.IsEnabled = index != 0 || choosing;
    }

    private void ShowCatalog(bool forOrder)
    {
        choosing = forOrder;
        Page(0, choosing ? "Выбор товара в заказ" : "Каталог");
        OrdersButton.Visibility = Staff && !choosing ? Visibility.Visible : Visibility.Collapsed;
        CartButton.Visibility = !Guest && !choosing ? Visibility.Visible : Visibility.Collapsed;
        CatalogControls.Visibility = Guest ? Visibility.Collapsed : Visibility.Visible;
        products = db.LoadProducts();
        if (Guest)
        {
            Products.ItemsSource = products;
            return;
        }
        var category = Category.SelectedItem as string;
        var categories = new[] { "Все категории" }.Concat(db.Categories()).ToArray();
        Category.ItemsSource = categories;
        Category.SelectedItem = category != null && categories.Contains(category) ? category : "Все категории";
        ApplyFilter();
    }

    private void Filter(object sender, RoutedEventArgs e) => ApplyFilter();
    private void ApplyFilter()
    {
        if (Guest)
            return;
        var text = Search.Text.Trim();
        var filtered = products.Where(p => p.Matches(text));
        if (Category.SelectedIndex > 0)
            filtered = filtered.Where(p => p.Category == (string)Category.SelectedItem);
        Products.ItemsSource = Sort.SelectedIndex == 0
            ? filtered.OrderBy(p => p.Price).ToList()
            : filtered.OrderByDescending(p => p.Price).ToList();
    }

    private void SelectProduct(object sender, SelectionChangedEventArgs e)
    {
        if (Products.SelectedItem is not Product selected)
            return;
        Products.SelectedItem = null;
        ShowProduct(selected.Id);
    }

    private void ShowProduct(int id)
    {
        var selected = db.LoadProducts(id).SingleOrDefault()
            ?? throw new InvalidOperationException("Товар уже удалён. Вернитесь кнопкой «Назад» и выберите другую модель.");
        var sizes = db.LoadSizes(id);
        Page(1, "Карточка товара");
        product = selected;
        ProductDetails.DataContext = product;
        var previousSize = (SizeChoice.SelectedItem as ComboBoxItem)?.Value;
        SizeRange.Text = "Размерный ряд: " + string.Join(", ", sizes.Select(s => s.Size));
        var available = sizes.Select(s => s with
        {
            MaxCount = Math.Max(0, s.MaxCount - SelectedItems.Where(i => i.StockItemId == s.Value).Sum(i => i.Count))
        }).ToArray();
        SizeChoice.ItemsSource = available;
        SizeChoice.SelectedItem = available.FirstOrDefault(s => s.Value == previousSize)
            ?? available.FirstOrDefault(s => s.MaxCount > 0) ?? available.FirstOrDefault();
        Quantity.Text = "1";
        AddButton.Content = choosing ? "Добавить в заказ" : "В корзину";
        AddButton.Visibility = Guest ? Visibility.Collapsed : Visibility.Visible;
        ValidateProductQuantity(this, new RoutedEventArgs());
    }

    private void AddItem(object sender, RoutedEventArgs e)
    {
        if (Guest)
            return;
        if (SizeChoice.SelectedItem is not ComboBoxItem size || !int.TryParse(Quantity.Text, out int count) || count <= 0)
            throw new InvalidOperationException("Выберите доступный размер и введите целое положительное количество пар.");
        if (count > size.MaxCount)
            throw new InvalidOperationException($"Осталось {size.MaxCount} пар выбранного размера. Уменьшите количество.");
        var item = new CartItem
        {
            StockItemId = size.Value,
            ProductName = product.Name,
            Manufacture = product.Manufacture,
            SizeName = size.Size,
            Count = count,
            Price = product.Price,
            Discount = product.Discounted ? 25 : 0
        };
        var existing = SelectedItems.FirstOrDefault(i => i.StockItemId == item.StockItemId);
        if (existing == null)
            SelectedItems.Add(item);
        else if (existing.Price != item.Price || existing.Discount != item.Discount)
            throw new InvalidOperationException("Цена изменилась. Удалите прежнюю позицию и выберите товар заново.");
        else
            existing.Count += item.Count;
        ShowProduct(product.Id);
        Added.Text = "Товар добавлен.";
    }

    private void OpenCart(object sender, RoutedEventArgs e)
    {
        if (!Guest)
            ShowOrder(new OrderDraft { UserId = userId, Items = cart, FromCart = true });
    }

    private void OpenOrders(object sender, RoutedEventArgs e)
    {
        if (Staff)
            ShowOrders();
    }

    private void ShowOrders()
    {
        Orders.ItemsSource = db.Orders();
        Page(2, "Заказы");
    }

    private int SelectedOrderId() => Orders.SelectedItem is DataRowView row ? Convert.ToInt32(row["id"])
        : throw new InvalidOperationException("Выберите заказ в таблице.");

    private void NewOrder(object sender, RoutedEventArgs e)
    {
        if (!Staff)
            return;
        ShowOrder(new OrderDraft { UserId = userId });
    }

    private void ViewOrder(object sender, RoutedEventArgs e)
    {
        if (Staff)
            ShowOrder(db.LoadOrder(SelectedOrderId()));
    }

    private void DeleteOrder(object sender, RoutedEventArgs e)
    {
        if (!Staff)
            return;
        var id = SelectedOrderId();
        if (!Confirm("Удалить заказ? Все его товары вернутся на склад."))
            return;
        db.DeleteOrder(id);
        ShowOrders();
    }

    private void ShowOrder(OrderDraft draft)
    {
        var customers = db.Users.Select(u => new { id = u.Id, ФИО = u.Фамилия + " " + u.Имя + " " + u.Отчество })
            .OrderBy(u => u.ФИО).ToList();
        if (draft.Id is int orderId)
            draft.Items = db.OrderItems(orderId);
        order = draft;
        Page(3, draft.Id is { } id ? $"Состав заказа №{id}" : draft.FromCart ? "Корзина" : "Новый заказ");
        OrderDate.SelectedDate = draft.Date;
        bool creating = draft.Id == null;
        Customer.ItemsSource = customers;
        Customer.SelectedValue = draft.UserId;
        Customer.IsEnabled = creating && !draft.FromCart && Staff;
        OrderDate.IsEnabled = creating ? Customer.IsEnabled : Admin;
        SaveButton.Visibility = ChooseButton.Visibility = QuantityEditor.Visibility = creating ? Visibility.Visible : Visibility.Collapsed;
        RemoveButton.Visibility = creating || Admin ? Visibility.Visible : Visibility.Collapsed;
        RefreshItems();
    }

    private void OrderDateChanged(object sender, SelectionChangedEventArgs e)
    {
        if (OrderDate.SelectedDate == order.Date)
            return;
        try
        {
            if (OrderDate.SelectedDate is not DateTime date || (order.Id != null && !Admin))
                return;
            if (order.Id is int id)
                db.ChangeDate(id, date);
            order.Date = date;
        }
        finally
        {
            OrderDate.SelectedDate = order.Date;
        }
    }

    private void RefreshItems()
    {
        Items.ItemsSource = null;
        Items.ItemsSource = order.Items;
        Total.Text = $"Итого: {order.Items.Sum(item => item.Total):N2} ₽";
        SaveButton.IsEnabled = order.Items.Count > 0;
        RemoveButton.IsEnabled = ChangeQuantityButton.IsEnabled = false;
    }

    private void ChooseItem(object sender, RoutedEventArgs e)
    {
        if (Guest || order.Id != null)
            return;
        if (Customer.SelectedValue is int customer)
            order.UserId = customer;
        ShowCatalog(true);
    }

    private void RemoveItem(object sender, RoutedEventArgs e)
    {
        if (Guest)
            return;
        if (Items.SelectedItem is not CartItem item)
            throw new InvalidOperationException("Выберите позицию в таблице.");
        if (order.Id is { } id)
        {
            if (!Admin || !Confirm("Удалить позицию из заказа и вернуть товар на склад?"))
                return;
            db.DeleteOrder(id, item.StockItemId);
            order.Items = db.OrderItems(id);
        }
        else
            order.Items.Remove(item);
        RefreshItems();
        if (order.Id != null && order.Items.Count == 0)
            Back();
    }

    private void SaveOrder(object sender, RoutedEventArgs e)
    {
        if (Guest || order.Id != null)
            return;
        if (OrderDate.SelectedDate is not DateTime date || Customer.SelectedValue is not int customer)
            throw new InvalidOperationException("Выберите корректную дату и клиента из списка.");
        if (!Confirm("Подтвердить оформление заказа?"))
            return;
        order.Id = db.SaveOrder(customer, date, order.Items);
        if (order.FromCart)
            cart.Clear();
        MessageBox.Show("Заказ оформлен.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
        Back();
    }

    private void Logout(object sender, RoutedEventArgs e)
    {
        if (!Confirm("Выйти из аккаунта? Несохранённые позиции будут потеряны."))
            return;
        Application.Current.ShutdownMode = ShutdownMode.OnExplicitShutdown;
        Close();
        ((App)Application.Current).SignIn();
    }

    private void SelectLine(object sender, SelectionChangedEventArgs e)
    {
        if (Items.SelectedItem is CartItem item)
            LineQuantity.Text = item.Count.ToString();
        RemoveButton.IsEnabled = ChangeQuantityButton.IsEnabled = Items.SelectedItem != null;
    }

    private void ChangeQuantity(object sender, RoutedEventArgs e)
    {
        if (Guest || order.Id != null)
            return;
        if (Items.SelectedItem is not CartItem item || !int.TryParse(LineQuantity.Text, out var count) || count <= 0)
            throw new InvalidOperationException("Выберите позицию и введите целое положительное количество пар.");
        if (count > db.Available(item.StockItemId))
            throw new InvalidOperationException("Недостаточно товара на складе. Уменьшите количество.");
        item.Count = count;
        RefreshItems();
    }

    private void OnlyDigits(object sender, TextCompositionEventArgs e) => e.Handled = !e.Text.All(char.IsAsciiDigit);

    private void ValidateProductQuantity(object sender, RoutedEventArgs e)
    {
        if (Added == null)
            return;
        Added.Text = "";
        var size = SizeChoice.SelectedItem as ComboBoxItem;
        var countValid = int.TryParse(Quantity.Text, out int count) && count > 0;
        AddButton.IsEnabled = size != null && size.MaxCount > 0 && countValid;
        QuantityHint.Text = size == null ? "Нет доступных размеров. Выберите другую модель."
            : !countValid ? "Введите целое положительное количество пар."
            : "";
        QuantityHint.Visibility = QuantityHint.Text.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
    }

    private void PasteDigits(object sender, DataObjectPastingEventArgs e)
    {
        if (e.DataObject.GetData(DataFormats.UnicodeText) is not string text || text.Length == 0 || !text.All(char.IsAsciiDigit))
            e.CancelCommand();
    }
}
