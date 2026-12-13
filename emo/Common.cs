global using System.Data;
using Microsoft.Data.SqlClient;

namespace emo;

static class Program
{
    [STAThread]
    static void Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = new("ru-RU");
        ApplicationConfiguration.Initialize();
        Application.ThreadException += (_, e) => MessageBox.Show(e.Exception.Message,
            "Ошибка — проверьте данные и повторите действие", MessageBoxButtons.OK, MessageBoxIcon.Error);
        Application.Run(new LoginForm());
    }
}

static class User
{
    public static int Id, Role;
    public static string Name = "Гость";
    public static bool Staff => Role is 1 or 2;
    public static bool Admin => Role == 1;
    public static bool Guest => Id == 0;
}

static class Ui
{
    private static readonly string Root = Path.Combine(AppContext.BaseDirectory, "Resources");
    public static readonly Icon Icon = new(Path.Combine(Root, "icon.ico"));
    public static bool Ask(string text) => MessageBox.Show(text, "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    public static void Info(string text) => MessageBox.Show(text, "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
    public static void Photo(PictureBox box, string name)
    {
        var path = Path.Combine(Root, Path.GetFileName(name.Trim()));
        box.Image = Image.FromFile(File.Exists(path) ? path : Path.Combine(Root, "picture.png"));
        box.Disposed += (_, _) => box.Image.Dispose();
    }

    public static void Open(Form form, Action? refresh = null)
    {
        using (form)
            form.ShowDialog(Form.ActiveForm);
        refresh?.Invoke();
    }

    public static DataRow? Selected(DataGridView grid) => (grid.CurrentRow?.DataBoundItem as DataRowView)?.Row;
    public static void FormatGrid(object? sender, DataGridViewBindingCompleteEventArgs e)
    {
        var grid = (DataGridView)sender!;
        foreach (DataGridViewColumn col in grid.Columns)
        {
            col.Visible = col.Name is not ("id" or "Скидка");
            col.DefaultCellStyle.Format = col.Name == "Размер" ? "0.#" : col.ValueType == typeof(decimal) ? "N2" : "";
            col.FillWeight = col.Name switch { "Наименование товара" => 270, "Размер" => 65, "Производство" => 135, _ => 100 };
        }
    }
}

public static class DBHelper
{
    private static readonly string Connection = Environment.GetEnvironmentVariable("EMO_CONNECTION")
        ?? @"Server=.;Database=demo;Integrated Security=True;TrustServerCertificate=True";

    private static SqlCommand Command(SqlConnection db, SqlTransaction? tx, string sql, params (string, object?)[] args)
    {
        var cmd = new SqlCommand(sql, db, tx);
        foreach (var (name, value) in args)
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return cmd;
    }

    public static DataTable Query(string sql, params (string, object?)[] args)
    {
        using var db = new SqlConnection(Connection);
        using var cmd = Command(db, null, sql, args);
        using var adapter = new SqlDataAdapter(cmd);
        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }

    // Без номера заказа получаем пустую таблицу той же структуры для корзины.
    public static DataTable OrderItems(int? id = null)
    {
        var rows = Query(@"SELECT si.id,p.[Наименование товара],m.Производство,s.Размер,os.Количество,q.Цена,q.Скидка
            FROM Order_stock os JOIN Order_prices q ON q.id_order=os.id_order AND q.id_stock_items=os.id_stock_items
            JOIN Stock_items si ON si.id=os.id_stock_items JOIN Products p ON p.id=si.id_tovar
            JOIN Sizes s ON s.id=si.id_sizes LEFT JOIN Manufactures m ON m.id=p.id_manufactures
            WHERE os.id_order=@id", ("@id", id));
        rows.PrimaryKey = [rows.Columns["id"]!];
        rows.Columns.Add("Сумма", typeof(decimal), "Количество * Цена");
        return rows;
    }

    public static DataTable Products(int? id = null, string text = "", string category = "", bool descending = false)
    {
        var end = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        // Полуоткрытый интервал включает весь последний день предыдущего месяца.
        return Query(@"
            SELECT p.id, p.[Наименование товара], p.Изображение, p.Состав, p.Описание, m.Производство,
                c.Категория, sub.Подкатегория, p.Цена AS Прайс, sale.Скидка,
                CAST(p.Цена*(100-sale.Скидка)/100 AS decimal(18,2)) AS Цена,
                (SELECT ISNULL(SUM(count),0) FROM Stock_items WHERE id_tovar=p.id) AS Всего
            FROM Products p JOIN Categories c ON c.id=p.id_category
            LEFT JOIN Subcategories sub ON sub.id=p.id_subcategory
            LEFT JOIN Manufactures m ON m.id=p.id_manufactures
            CROSS APPLY (SELECT CASE WHEN EXISTS (SELECT 1 FROM Order_stock os
                JOIN Orders_import o ON o.id=os.id_order JOIN Stock_items si ON si.id=os.id_stock_items
                WHERE si.id_tovar=p.id AND o.[Дата заказа]>=@start AND o.[Дата заказа]<@end)
                THEN 0 ELSE 25 END AS Скидка) sale
            WHERE (@id IS NULL OR p.id=@id) AND (@cat='' OR c.Категория=@cat)
              AND (@text='' OR CHARINDEX(@text,p.[Наименование товара])>0 OR CHARINDEX(@text,p.Описание)>0)
            ORDER BY Цена " + (descending ? "DESC" : "ASC") + ", p.id",
            ("@id", id), ("@cat", category), ("@text", text), ("@start", end.AddMonths(-1)), ("@end", end));
    }

    public static int SaveOrder(int customer, DateTime date, DataTable items)
    {
        if (items.Rows.Count == 0 || items.AsEnumerable().Any(r => (int)r["Количество"] <= 0))
            throw new InvalidOperationException("Добавьте товар и укажите положительное количество пар.");
        using var db = new SqlConnection(Connection);
        db.Open();
        using var tx = db.BeginTransaction();
        using var create = Command(db, tx, @"INSERT INTO Orders_import ([Дата заказа],id_user)
            OUTPUT INSERTED.id VALUES (@date,@user)", ("@date", date), ("@user", customer));
        int id = Convert.ToInt32(create.ExecuteScalar());
        // Списание и фиксация цены должны пройти для всех позиций либо откатиться вместе.
        foreach (DataRow row in items.Select("", "id"))
        {
            using var line = Command(db, tx, @"
                UPDATE Stock_items SET count=count-@qty WHERE id=@stock AND count>=@qty;
                IF @@ROWCOUNT=0 THROW 50002, N'Недостаточно товара. Обновите каталог и уменьшите количество.', 1;
                INSERT INTO Order_stock (id_order,id_stock_items,Количество) VALUES (@id,@stock,@qty);
                INSERT INTO Order_prices (id_order,id_stock_items,Цена,Скидка) VALUES (@id,@stock,@price,@discount)",
                ("@id", id), ("@stock", row["id"]), ("@qty", row["Количество"]),
                ("@price", row["Цена"]), ("@discount", row["Скидка"]));
            line.ExecuteNonQuery();
        }
        tx.Commit();
        return id;
    }

    public static void DeleteOrder(int id, int? stock = null)
    {
        using var db = new SqlConnection(Connection);
        db.Open();
        using var tx = db.BeginTransaction();
        using var cmd = Command(db, tx, @"SELECT id FROM Orders_import WITH (UPDLOCK) WHERE id=@id;
            UPDATE si SET count=count+os.Количество FROM Stock_items si
            JOIN Order_stock os ON si.id=os.id_stock_items
            WHERE os.id_order=@id AND (@stock IS NULL OR si.id=@stock);
            DELETE FROM Order_stock WHERE id_order=@id AND (@stock IS NULL OR id_stock_items=@stock);
            DELETE FROM Orders_import WHERE id=@id AND NOT EXISTS (SELECT 1 FROM Order_stock WHERE id_order=@id)",
            ("@id", id), ("@stock", stock));
        cmd.ExecuteNonQuery();
        tx.Commit();
    }
}
