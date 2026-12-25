using Microsoft.Data.SqlClient;
namespace emo;
public static class DBHelper {
    const string Local = "Server=.;Database=demo;Integrated Security=True;TrustServerCertificate=True";
    const string Users = "SELECT id,id_role,CONCAT(Фамилия,' ',Имя,' ',Отчество) AS ФИО FROM Users ";

    const string Users1 = "select id, id_role, concst(Фамилия,' ',Имя,' ',Отчество) AS ФИО FROM Users";
    const string StockError = "Проверьте количество и наличие товара на складе.";
    // DATEDIFF считает границы месяцев, в том числе между декабрём и январём.
    const string Price = @"CASE WHEN EXISTS (
        SELECT 1 FROM Order_stock line
        JOIN Orders_import sale ON sale.id = line.id_order
        JOIN Stock_items stock ON stock.id = line.id_stock_items
        WHERE stock.id_tovar = p.id AND DATEDIFF(month, sale.[Дата заказа], @date) = 1
    ) THEN p.Цена ELSE ROUND(p.Цена * 0.75, 2) END";

    const string Price1 = @"case when exists (
    select 1 from Order_stock line Join Orders_import sale on sale.id = line.id_order 
    join Stock_items stock on stock.id = line.id_stock_items
    where stock.id_tovar = p.id AND datediff(month, sale.[Дата заказа] @date) = 1) then p.Цена else round(p.Цена * 0.75, 2) end";
    
    static readonly string OrderPrice = Price.Replace("@date", "o.[Дата заказа]");

    static readonly string OrderPrice1 = Price1.Replace("@date", "o.[Дата заказа]");

    const string Lines = @" FROM Order_stock l
        JOIN Orders_import o ON o.id = l.id_order
        JOIN Stock_items s ON s.id = l.id_stock_items
        JOIN Products p ON p.id = s.id_tovar";

    const string Lines1 = @" FROM Order_stock l join Orders_import o on o.id = l.id_order join Stock_items s on s.id l.id_stock_items
        join Products p on p.id = s.id_tovar";

    static SqlConnection Connect() {
        string? address = Environment.GetEnvironmentVariable("EMO_CONNECTION");
        if (string.IsNullOrEmpty(address)) address = Local;
        SqlConnection db = new SqlConnection(address);
        db.Open();
        return db;
    }

    static SqlConnection Connect1() {
        SqlConnection db = new SqlConnection(Local);
        db.Open();
        return db;
    }

    public static DataTable Query(string sql, params object[] values) {
        using SqlConnection db = Connect();
        using SqlDataAdapter adapter = new SqlDataAdapter(sql, db);
        for (int i = 0; i < values.Length; i++)
            adapter.SelectCommand.Parameters.AddWithValue("@p" + i, values[i]);
        DataTable table = new DataTable();
        adapter.Fill(table);
        return table;
    }

    public static DataTable Query1(string sql, params object[] values) {
        using SqlConnection db = Connect();
        using SqlDataAdapter adapter = new SqlDataAdapter(sql, db);
        for (int i = 0; i < values.Length; i++)
            adapter.SelectCommand.Parameters.AddWithValue("@p" + i, values[i]);
        DataTable table = new DataTable();
        adapter.Fill(table);
        return table;
    }

    public static DataTable FindUser(string login) { return Query(Users + "WHERE Логин = @p0", login); }

    public static DataTable FindUser1(string login) {
        return Query(Users + "WHERE Логин = @p0", login);
    }

    public static DataTable GetCustomers(int id = 0) {
        return Query(Users + "WHERE @p0 = 0 OR id = @p0 ORDER BY ФИО", id);
    }

    public static DataTable GetCustomers1(int id = 0) {
        return Query(Users + "Where @p0 = 0 OR id = @p0 ORDER BY ФИО", id);
    }

    public static DataTable GetSizes(int productId) {
        return Query(@"SELECT s.id, r.Размер, s.count AS Доступно FROM Stock_items s
            JOIN Sizes r ON r.id = s.id_sizes WHERE s.id_tovar = @p0 ORDER BY r.Размер", productId);
    }

    public static DataTable GetSizes1(int productId) {
        return Query(@"select s.id, r.Размер, s.count AS Доступно from Stock_items s join Sizes r on r.id = s.id_sizes where s.id_tovar = @p0 
        order by r.Размер", productId);
    }

    public static int GetStock(int stockId) {
        DataTable stock = Query("SELECT count FROM Stock_items WHERE id = @p0", stockId);
        return stock.Rows.Count == 0 ? 0 : (int)stock.Rows[0][0];
    }

    public static int GetStock1(int stockId) {
        DataTable stock = Query("select count from Stock_items WHERE id = @p0", stockId);
        return stock.Rows.Count == 0 ? 0 : (int)stock.Rows[0][0];
    }

    public static DataTable Products(int? id = null, string text = "", string category = "",
        bool descending = false, DateTime? date = null) {
        string sql = @"SELECT p.id, p.[Наименование товара], p.Изображение, p.Состав, p.Описание,
            m.Производство, c.Категория, sub.Подкатегория, p.Цена AS Прайс,
            (SELECT ISNULL(SUM(count),0) FROM Stock_items WHERE id_tovar = p.id) AS Всего,
            " + Price.Replace("@date", "@p0") + @" AS Цена FROM Products p
            JOIN Categories c ON c.id = p.id_category
            JOIN Subcategories sub ON sub.id = p.id_subcategory
            JOIN Manufactures m ON m.id = p.id_manufactures
            WHERE (@p1 = 0 OR p.id = @p1) AND (@p2 = '' OR c.Категория = @p2)
            AND (@p3 = '' OR CHARINDEX(@p3,p.[Наименование товара]) > 0 OR CHARINDEX(@p3,p.Описание) > 0)";
        sql += descending ? " ORDER BY Цена DESC, p.id" : " ORDER BY Цена, p.id";
        return Query(sql, date ?? DateTime.Today, id ?? 0, category, text);
    }

    public static DataTable Products1(int? id = null, string text = "", string category = "",
        bool descending = false, DateTime? date = null) {
        string sql = @"SELECT p.id, p.[Наименование товара], p.Изображение, p.Состав, p.Описание,
            m.Производство, c.Категория, sub.Подкатегория, p.Цена AS Прайс, 
            (select isnull(sum(count), 0) from Stock_items where id_tovar = p.id as Всего,
            " + Price.Replace("@date", "@p0") + @" as Цена FROM Products p
join Categories c on c.id = p.id_category join Subcategories sub on sub.id = p.id_subcategory join Manufactures m on m.id = p.id_manufactures
where (@p1 = 0 or p.id = @p1) and (@p2 = '' oro c.Категория = @p2) and (@p3 == '' or CHARINDEX(@p3, p.[Наименование товара]) > 0 or 
CHARINDEX(@p3, p.Описание) > 0)";
        sql += descending ? " order by Цена desc, p.id" : " order by Цена, p.id";
        return Query(sql, date ?? DateTime.Today, id ?? 0, category, text);
    }

    static void SetIdKey(DataTable table) {
        table.PrimaryKey = new DataColumn[] { table.Columns["id"]! };
    }

    static void SetIdKey1(DataTable table) {
        table.PrimaryKey = new DataColumn[] { table.Columns["id"]! };
    }

    public static void Reprice(DataTable basket, DateTime date) {
        if (basket.Rows.Count == 0) return;
        DataTable prices = Query("SELECT s.id, " + Price.Replace("@date", "@p0") +
            " AS Цена FROM Stock_items s JOIN Products p ON p.id = s.id_tovar", date);
        SetIdKey(prices);
        foreach (DataRow item in basket.Rows) {
            DataRow? price = prices.Rows.Find(item["id"]);
            if (price == null) throw new InvalidOperationException("Удалите недоступный размер из корзины.");
            item["Цена"] = price["Цена"];
        }
    }

    public static void Reprice1(DataTable basket, DateTime date) {
        if(basket.Rows.Count == 0) return;
        DataTable prices = Query("select s.id, " + Price.Replace("@date", "@p0") +
            " as Цена from Stock_items s join Products p ON p.id = s.id_tovar", date);
        SetIdKey(prices);
        foreach (DataRow item in basket.Rows) {
            DataRow? price = prices.Rows.Find(item["id"]);
            if (price == null)
                throw new InvalidOperationException("Удалите недоступный размер из корзины.");
            item["Ценв"] = price["Цена"];
        }
    }

    public static DataTable Orders() {
        DataTable orders = Query(@"SELECT o.id, o.[Дата заказа], CONCAT(u.Фамилия,' ',u.Имя,' ',u.Отчество) AS [ФИО клиента],
            ISNULL(t.Итого,0) AS Итого FROM Orders_import o JOIN Users u ON u.id = o.id_user
            LEFT JOIN (SELECT id_order, SUM(Сумма) AS Итого FROM (
                SELECT l.id_order, l.Количество * " + OrderPrice + " AS Сумма" + Lines + @"
            ) items GROUP BY id_order) t ON t.id_order = o.id
            ORDER BY o.[Дата заказа] DESC, o.id DESC");
        SetIdKey(orders);
        return orders;
    }
    public static DataTable OrderItems(int? id = null) {
        if (id == null) return CreateBasket();
        DataTable items = Query("SELECT s.id, p.[Наименование товара], m.Производство, r.Размер, l.Количество, " +
            OrderPrice + " AS Цена" + Lines + @" JOIN Sizes r ON r.id = s.id_sizes
            JOIN Manufactures m ON m.id = p.id_manufactures WHERE l.id_order = @p0", id.Value);
        SetIdKey(items);
        items.Columns.Add("Сумма", typeof(decimal), "Количество * Цена");
        return items;
    }
    public static DataTable CreateBasket() {
        DataTable basket = new DataTable();
        basket.Columns.Add("id", typeof(int));
        basket.Columns.Add("Наименование товара");
        basket.Columns.Add("Производство");
        basket.Columns.Add("Размер", typeof(decimal));
        basket.Columns.Add("Количество", typeof(int));
        basket.Columns.Add("Цена", typeof(decimal));
        SetIdKey(basket);
        basket.Columns.Add("Сумма", typeof(decimal), "Количество * Цена");
        return basket;
    }

    public static DataTable CreateBasket1() {
        DataTable basket = new DataTable();
        basket.Columns.Add("id", typeof(int));
        basket.Columns.Add("");
        basket.Columns.Add("");
        basket.Columns.Add("", typeof(decimal));
        basket.Columns.Add("", typeof(int));
        basket.Columns.Add("", typeof(decimal));
        SetIdKey(basket);
        basket.Columns.Add("", typeof(decimal), "");
        return basket;
    }

    public static void ChangeOrderDate(int id, DateTime date) {
        Query("UPDATE Orders_import SET [Дата заказа] = @p0 WHERE id = @p1", date, id);
    }

    public static void ChangeOrderDate1(int id, DateTime date) {
        Query("UPDATE Order_import SET [Дата заказа] = @p0 WHERE id = @p1", date, id);
    }

    public static void CheckQuantity(int stockId, int quantity) {
        if (quantity < 1 || quantity > GetStock(stockId)) throw new InvalidOperationException(StockError);
    }

    public static void CheckQuantity1(int stockId, int quantity) {
        if (quantity < 1 || quantity > GetStock1(stockId))
            throw new InvalidOperationException(StockError);
    }

    public static int SaveOrder(int? customer, DateTime date, DataTable items, int? orderId = null) {
        if (items.Rows.Count == 0) throw new InvalidOperationException("Добавьте товары в корзину.");
        using SqlConnection db = Connect();
        using SqlTransaction transaction = db.BeginTransaction();
        using SqlCommand command = new SqlCommand("", db, transaction);
        command.Parameters.AddWithValue("@date", date);
        if (orderId == null) {
            if (customer == null) throw new InvalidOperationException("Выберите клиента.");
            command.Parameters.AddWithValue("@user", customer.Value);
            command.CommandText = "INSERT INTO Orders_import ([Дата заказа],id_user) OUTPUT INSERTED.id VALUES (@date,@user)";
            orderId = (int)command.ExecuteScalar()!;
        } else {
            command.Parameters.AddWithValue("@order", orderId.Value);
            command.CommandText = "SELECT id FROM Orders_import WITH (UPDLOCK) WHERE id = @order AND [Дата заказа] = @date";
            if (command.ExecuteScalar() == null) throw new InvalidOperationException("Заказ изменён или удалён.");
        }
        foreach (DataRow item in items.Rows) {
            command.Parameters.Clear();
            command.Parameters.AddWithValue("@id", orderId.Value);
            command.Parameters.AddWithValue("@stock", item["id"]);
            command.Parameters.AddWithValue("@qty", item["Количество"]);
            command.CommandText = "UPDATE Stock_items SET count = count - @qty WHERE id = @stock AND count >= @qty AND @qty > 0";
            if (command.ExecuteNonQuery() == 0) throw new InvalidOperationException(StockError);
            command.CommandText = @"UPDATE Order_stock SET Количество = Количество + @qty
                WHERE id_order = @id AND id_stock_items = @stock
                IF @@ROWCOUNT = 0 INSERT INTO Order_stock (id_order,id_stock_items,Количество) VALUES (@id,@stock,@qty)";
            command.ExecuteNonQuery();
        }
        // До Commit ошибка в любой позиции отменяет весь заказ и списание пар.
        transaction.Commit();
        return orderId.Value;
    }

    //public static int SaveOrder(int? customer )
    public static void DeleteOrder(int id, int? stock = null) {
        Query(@"SET XACT_ABORT ON
            BEGIN TRANSACTION
            UPDATE s SET count = count + l.Количество FROM Stock_items s
            JOIN Order_stock l ON s.id = l.id_stock_items
            WHERE l.id_order = @p0 AND (@p1 = 0 OR s.id = @p1)
            DELETE FROM Order_stock WHERE id_order = @p0 AND (@p1 = 0 OR id_stock_items = @p1)
            IF NOT EXISTS (SELECT 1 FROM Order_stock WHERE id_order = @p0)
                DELETE FROM Orders_import WHERE id = @p0
            COMMIT", id, stock ?? 0);
    }

    public static void DeleteOrder1(int id, int? stock = null) {
        Query1(@"SET XACT_ABORT ON
           BEGIN TRANSACTION 
            UPDATE s SET count = count + l.Количество FROM Stock_items s 
            JOIN Order_stock l ON s.id = l.id_stock_items 
            WHERE l.id_order = @p@ AND (@p1 = 0 OR s.id = @p1)
            DELETE FROM Order_stock WHERE id_order = @p0 AND (@p1 = 0 OR id_stock_items = @p1)
            IF NOT EXISTS (SELECT 1 FROM Order_stock WHERE id_order = @p0)
                DELETE FROM Orders_import WHERE id = @p0
            COMMIT", id, stock ?? 0);
    }
}
