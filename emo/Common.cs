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

    public static void Hints(Control owner, params (Control control, string text)[] hints)
    {
        var tips = new ToolTip { InitialDelay = 350, AutoPopDelay = 12000, ShowAlways = true };
        owner.Disposed += (_, _) => tips.Dispose();
        foreach (var (control, text) in hints)
            tips.SetToolTip(control, text);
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
            if (col.Name == "Цена")
                col.HeaderText = "Цена за пару";
            if (col.Name == "Итого")
                col.HeaderText = "Итого, ₽";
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
        {
            var parameter = cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
            if (value is DateTime)
                parameter.SqlDbType = SqlDbType.DateTime2;
        }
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

    // Считаем по модели за календарный месяц до даты расчёта, независимо от размера.
    private const string PriceSql = @"
        CROSS APPLY (SELECT CASE WHEN EXISTS (
            SELECT 1 FROM Order_stock prev JOIN Orders_import po ON po.id=prev.id_order
            JOIN Stock_items ps ON ps.id=prev.id_stock_items
            WHERE ps.id_tovar=p.id AND DATEDIFF(month,po.[Дата заказа],calc.d)=1)
            THEN 0 ELSE 25 END AS Скидка) sale
        CROSS APPLY (SELECT CAST(p.Цена*(100-sale.Скидка)/100 AS decimal(18,2)) AS Цена) cost ";

    private const string LinesSql = @"SELECT os.id_order, si.id, p.[Наименование товара], m.Производство,
        s.Размер, os.Количество, cost.Цена, sale.Скидка
        FROM Order_stock os JOIN Orders_import o ON o.id=os.id_order
        JOIN Stock_items si ON si.id=os.id_stock_items JOIN Products p ON p.id=si.id_tovar
        JOIN Sizes s ON s.id=si.id_sizes LEFT JOIN Manufactures m ON m.id=p.id_manufactures
        CROSS APPLY (SELECT o.[Дата заказа] AS d) calc " + PriceSql;

    public static DataTable Orders() => Query(@"SELECT o.id, o.[Дата заказа],
        CONCAT(u.Фамилия,' ',u.Имя,' ',u.Отчество) AS [ФИО клиента], ISNULL(SUM(l.Количество*l.Цена),0) AS Итого
        FROM Orders_import o JOIN Users u ON u.id=o.id_user LEFT JOIN (" + LinesSql + @") l ON l.id_order=o.id
        GROUP BY o.id,o.[Дата заказа],u.Фамилия,u.Имя,u.Отчество ORDER BY o.[Дата заказа] DESC,o.id DESC");

    // Без номера получаем пустую таблицу той же структуры для корзины.
    public static DataTable OrderItems(int? id = null)
    {
        var rows = Query(LinesSql + " WHERE os.id_order=@id", ("@id", id));
        rows.Columns.Remove("id_order");
        rows.PrimaryKey = [rows.Columns["id"]!];
        rows.Columns.Add("Сумма", typeof(decimal), "Количество * Цена");
        return rows;
    }

    public static void Reprice(DataTable basket, DateTime date)
    {
        if (basket.Rows.Count == 0)
            return;
        var prices = Query(@"SELECT si.id,cost.Цена,sale.Скидка FROM Stock_items si
            JOIN Products p ON p.id=si.id_tovar CROSS APPLY (SELECT @date AS d) calc " + PriceSql, ("@date", date));
        prices.PrimaryKey = [prices.Columns["id"]!];
        foreach (DataRow item in basket.Rows)
        {
            var price = prices.Rows.Find(item["id"]) ?? throw new InvalidOperationException("Размер удалён. Удалите позицию из корзины.");
            item["Цена"] = price["Цена"];
            item["Скидка"] = price["Скидка"];
        }
    }

    public static DataTable Products(int? id = null, string text = "", string category = "", bool descending = false, DateTime? date = null)
    {
        return Query(@"SELECT p.id,p.[Наименование товара],p.Изображение,p.Состав,p.Описание,m.Производство,
            c.Категория,sub.Подкатегория,p.Цена AS Прайс,sale.Скидка,cost.Цена,
            (SELECT ISNULL(SUM(count),0) FROM Stock_items WHERE id_tovar=p.id) AS Всего
            FROM Products p JOIN Categories c ON c.id=p.id_category
            LEFT JOIN Subcategories sub ON sub.id=p.id_subcategory LEFT JOIN Manufactures m ON m.id=p.id_manufactures
            CROSS APPLY (SELECT @date AS d) calc " + PriceSql + @"
            WHERE (@id IS NULL OR p.id=@id) AND (@cat='' OR c.Категория=@cat)
              AND (@text='' OR CHARINDEX(@text,p.[Наименование товара])>0 OR CHARINDEX(@text,p.Описание)>0)
            ORDER BY cost.Цена " + (descending ? "DESC" : "ASC") + ", p.id",
            ("@id", id), ("@cat", category), ("@text", text), ("@date", date ?? DateTime.Today));
    }

    public static int SaveOrder(int? customer, DateTime date, DataTable items, int? orderId = null)
    {
        if (orderId.HasValue && !User.Staff)
            throw new InvalidOperationException("Добавлять позиции к оформленному заказу может только сотрудник.");
        if (items.Rows.Count == 0 || items.AsEnumerable().Any(r => (int)r["Количество"] <= 0))
            throw new InvalidOperationException("Добавьте товар и укажите положительное количество пар.");
        using var db = new SqlConnection(Connection);
        db.Open();
        using var tx = db.BeginTransaction();
        using var header = Command(db, tx, orderId == null
            ? "INSERT INTO Orders_import ([Дата заказа],id_user) OUTPUT INSERTED.id VALUES (@date,@user)"
            : "SELECT id FROM Orders_import WITH (UPDLOCK) WHERE id=@id AND [Дата заказа]=@date",
            ("@date", date), ("@user", customer), ("@id", orderId));
        int id = (int)(header.ExecuteScalar() ?? throw new InvalidOperationException("Заказ изменён или удалён. Обновите список."));
        // При нехватке любой позиции вся операция откатится вместе со списанием пар.
        foreach (DataRow row in items.Select("", "id"))
        {
            using var line = Command(db, tx, @"
                UPDATE Stock_items SET count=count-@qty WHERE id=@stock AND count>=@qty;
                IF @@ROWCOUNT=0 THROW 50002, N'Недостаточно товара. Обновите каталог и уменьшите количество.', 1;
                UPDATE Order_stock SET Количество=Количество+@qty WHERE id_order=@id AND id_stock_items=@stock;
                IF @@ROWCOUNT=0 INSERT INTO Order_stock (id_order,id_stock_items,Количество) VALUES (@id,@stock,@qty)",
                ("@id", id), ("@stock", row["id"]), ("@qty", row["Количество"]));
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
