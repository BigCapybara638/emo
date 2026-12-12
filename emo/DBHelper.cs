using System.Data;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace emo;

public class DBHelper : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder options) =>
        options.UseSqlServer(Environment.GetEnvironmentVariable("EMO_CONNECTION")
            ?? @"Server=USERS\SQLEXPRESS;Database=demo;Integrated Security=True;TrustServerCertificate=True");

    public DbSet<User> Users => Set<User>();
    private IDbConnection Connection => Database.GetDbConnection();

    public string[] Categories() => Database.SqlQuery<string>(
        $"SELECT [Категория] FROM Categories ORDER BY [Категория]").ToArray();

    public List<Product> LoadProducts(int? id = null)
    {
        var (start, end) = Pricing.PreviousMonth(DateTime.Today);
        return Connection.Query<Product>(@"
            SELECT p.id, p.[Наименование товара] AS Name, p.[Изображение] AS Image,
                c.[Категория] AS Category, sub.[Подкатегория] AS Subcategory, m.[Производство] AS Manufacture,
                p.[Состав] AS Composition, p.[Описание] AS Description, p.[Цена] AS BasePrice,
                (SELECT COALESCE(SUM(count),0) FROM Stock_items WHERE id_tovar=p.id) AS TotalCount,
                CASE WHEN EXISTS (SELECT 1 FROM Order_stock os
                    JOIN Orders_import o ON os.id_order=o.id JOIN Stock_items si ON os.id_stock_items=si.id
                    WHERE si.id_tovar=p.id AND o.[Дата заказа]>=@start AND o.[Дата заказа]<@end)
                    THEN 0 ELSE 1 END AS Discounted
            FROM Products p LEFT JOIN Categories c ON p.id_category=c.id
            LEFT JOIN Subcategories sub ON p.id_subcategory=sub.id
            LEFT JOIN Manufactures m ON p.id_manufactures=m.id WHERE @id IS NULL OR p.id=@id",
            new { start, end, id }).AsList();
    }

    public ComboBoxItem[] LoadSizes(int id) => Connection.Query<ComboBoxItem>(@"
        SELECT CAST(si.id AS int) AS Value, FORMAT(s.[Размер],'0.#','ru-RU') AS Size, CAST(si.count AS int) AS MaxCount
        FROM Stock_items si JOIN Sizes s ON si.id_sizes=s.id
        WHERE si.id_tovar=@id ORDER BY s.[Размер]", new { id }).ToArray();

    public int Available(int id) => Connection.ExecuteScalar<int>("SELECT count FROM Stock_items WHERE id=@id", new { id });

    public DataView Orders()
    {
        using var rows = Connection.ExecuteReader(@"SELECT o.id, o.[Дата заказа], u.[Фамилия], u.[Имя], u.[Отчество]
            FROM Orders_import o JOIN Users u ON o.id_user=u.id ORDER BY o.[Дата заказа] DESC");
        var table = new DataTable();
        table.Load(rows);
        return table.DefaultView;
    }

    public OrderDraft LoadOrder(int id) => Connection.QuerySingleOrDefault<OrderDraft>(
        "SELECT id, [Дата заказа] AS Date, id_user AS UserId FROM Orders_import WHERE id=@id", new { id })
        ?? throw new InvalidOperationException("Заказ уже удалён. Обновите список заказов.");

    public List<CartItem> OrderItems(int id) => Connection.Query<CartItem>(@"
        SELECT si.id AS StockItemId, p.[Наименование товара] AS ProductName, m.[Производство] AS Manufacture,
            FORMAT(s.[Размер],'0.#','ru-RU') AS SizeName, os.[Количество] AS Count, q.[Цена] AS Price, q.[Скидка] AS Discount
        FROM Order_stock os JOIN Order_prices q ON q.id_order=os.id_order AND q.id_stock_items=os.id_stock_items
        JOIN Stock_items si ON os.id_stock_items=si.id JOIN Products p ON si.id_tovar=p.id
        JOIN Sizes s ON si.id_sizes=s.id LEFT JOIN Manufactures m ON p.id_manufactures=m.id
        WHERE os.id_order=@id", new { id }).AsList();

    public void ChangeDate(int id, DateTime date)
    {
        if (Database.ExecuteSql($"UPDATE Orders_import SET [Дата заказа]={date} WHERE id={id}") == 0)
            throw new InvalidOperationException("Заказ уже удалён. Обновите список заказов.");
    }

    public int SaveOrder(int userId, DateTime date, List<CartItem> items)
    {
        if (items.Count == 0 || items.Any(i => i.Count <= 0 || i.Price < 0 || i.Discount is not (0 or 25)))
            throw new InvalidOperationException("Выберите товар, размер и положительное количество.");
        using var tx = Database.BeginTransaction();
        int id = Connection.ExecuteScalar<int>(@"INSERT INTO Orders_import ([Дата заказа],id_user)
            OUTPUT INSERTED.id VALUES (@date,@userId)", new { date, userId }, tx.GetDbTransaction());
        foreach (var item in items.OrderBy(i => i.StockItemId))
            Connection.Execute(@"
                UPDATE Stock_items SET count=count-@Count WHERE id=@StockItemId AND count>=@Count;
                IF @@ROWCOUNT=0 THROW 50002, N'Недостаточно товара. Обновите каталог и уменьшите количество.', 1;
                INSERT INTO Order_stock (id_order,id_stock_items,[Количество]) VALUES (@id,@StockItemId,@Count);
                INSERT INTO Order_prices (id_order,id_stock_items,[Цена],[Скидка]) VALUES (@id,@StockItemId,@Price,@Discount)",
                new { id, item.StockItemId, item.Count, item.Price, item.Discount }, tx.GetDbTransaction());
        tx.Commit();
        return id;
    }

    public void DeleteOrder(int id, int? stock = null)
    {
        using var tx = Database.BeginTransaction();
        Connection.Execute(@"SELECT id FROM Orders_import WITH (UPDLOCK) WHERE id=@id;
            UPDATE si SET count=count+os.[Количество] FROM Stock_items si
            JOIN Order_stock os ON si.id=os.id_stock_items
            WHERE os.id_order=@id AND (@stock IS NULL OR si.id=@stock);
            DELETE FROM Order_stock WHERE id_order=@id AND (@stock IS NULL OR id_stock_items=@stock);
            DELETE FROM Orders_import WHERE id=@id AND NOT EXISTS (SELECT 1 FROM Order_stock WHERE id_order=@id)",
            new { id, stock }, tx.GetDbTransaction());
        tx.Commit();
    }
}
