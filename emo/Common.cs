global using System.Data;
using Microsoft.Data.SqlClient;

namespace emo;

static class Program {
    [STAThread]
    static void Main() {
        System.Globalization.CultureInfo.CurrentCulture = new("ru-RU");
        ApplicationConfiguration.Initialize();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => MessageBox.Show(
            e.Exception is SqlException { Number: < 50000 } ? "Проверьте подключение к SQL Server и базу demo." : e.Exception.Message,
            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        Application.Run(new LoginForm());
    }
}

static class User {
    public static int Id, Role;
    public static string Name = "Гость";
    public static bool Staff => Role is 1 or 2;
    public static bool Admin => Role == 1;
    public static bool Guest => Id == 0;
    public static void Reset() => (Id, Role, Name) = (0, 0, "Гость");
}

static class Ui {
    private static readonly string Root = Path.Combine(AppContext.BaseDirectory, "Resources");
    private static readonly Icon Icon = new(Path.Combine(Root, "icon.ico"));
    public static bool Ask(string text) => MessageBox.Show(text, "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    public static void Setup(Control control, ToolTip tips) {
        if (control is Form form)
            form.Icon = Icon;
        if (control is DataGridView grid)
            grid.DataBindingComplete += FormatGrid;
        if (control is NumericUpDown box)
            box.TextChanged += (_, _) => CheckQuantity(box, tips);
        tips.ShowAlways = true;
        string text = tips.GetToolTip(control) ?? "";
        if (text != "") {
            control.MouseEnter += (_, _) => tips.Show(text, control, control.PointToClient(Cursor.Position) + new Size(12, 22), 6000);
            control.MouseLeave += (_, _) => tips.Hide(control);
        }
        foreach (Control child in control.Controls)
            Setup(child, tips);
    }

    private static void CheckQuantity(NumericUpDown box, ToolTip tips) {
        if (box.Text != "" && (!int.TryParse(box.Text, out int n) || n < 1 || n > box.Maximum))
            tips.Show($"Введите целое число от 1 до {box.Maximum}.", box, 0, box.Height, 3000);
    }

    public static void Photo(PictureBox box, string name) {
        var path = Path.Combine(Root, Path.GetFileName(name.Trim()));
        box.Image = Image.FromFile(File.Exists(path) ? path : Path.Combine(Root, "picture.png"));
        box.Disposed += (_, _) => box.Image.Dispose();
    }

    public static DialogResult Open(Form form, Action? refresh = null) {
        using var dialog = form;
        var result = dialog.ShowDialog(Form.ActiveForm);
        refresh?.Invoke();
        return result;
    }

    public static DataRow? Selected(DataGridView grid) => (grid.CurrentRow?.DataBoundItem as DataRowView)?.Row;

    private static void FormatGrid(object? sender, DataGridViewBindingCompleteEventArgs e) {
        foreach (DataGridViewColumn col in ((DataGridView)sender!).Columns) {
            col.Visible = col.Name != "id";
            col.DefaultCellStyle.Format = col.Name == "Размер" ? "0.#" : col.ValueType == typeof(decimal) ? "N2" : "";
            col.HeaderText = col.Name switch { "Цена" => "Цена за пару", "Итого" => "Итого, ₽", _ => col.Name };
            col.FillWeight = col.Name switch { "Наименование товара" => 270, "Размер" => 65, "Производство" => 135, _ => 100 };
        }
    }
}

public static class DBHelper {
    public const string Users = "SELECT id,id_role,CONCAT(Фамилия,' ',Имя,' ',Отчество) AS ФИО FROM Users ";
    private static readonly string Connection = Environment.GetEnvironmentVariable("EMO_CONNECTION")
        ?? @"Server=.;Database=demo;Integrated Security=True;TrustServerCertificate=True";

    private static SqlCommand Command(SqlConnection db, SqlTransaction? tx, string sql, params (string, object?)[] args) {
        var cmd = new SqlCommand(sql, db, tx);
        foreach (var (name, value) in args)
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        return cmd;
    }

    public static DataTable Query(string sql, params (string, object?)[] args) {
        using var db = new SqlConnection(Connection);
        using var cmd = Command(db, null, sql, args);
        using var adapter = new SqlDataAdapter(cmd);
        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }

    // Считаем по модели за календарный месяц до даты расчёта, независимо от размера.
    private static string PriceSql(string date) => $@"CAST(p.Цена * IIF(EXISTS (
        SELECT 1 FROM Order_stock prev JOIN Orders_import po ON po.id=prev.id_order
        JOIN Stock_items ps ON ps.id=prev.id_stock_items
        WHERE ps.id_tovar=p.id AND DATEDIFF(month,po.[Дата заказа],{date})=1),
        1, 0.75) AS decimal(18,2)) AS Цена";

    private static readonly string LinesSql = $@"SELECT os.id_order, si.id, p.[Наименование товара], m.Производство,
        s.Размер, os.Количество, {PriceSql("o.[Дата заказа]")}
        FROM Order_stock os JOIN Orders_import o ON o.id=os.id_order
        JOIN Stock_items si ON si.id=os.id_stock_items JOIN Products p ON p.id=si.id_tovar
        JOIN Sizes s ON s.id=si.id_sizes JOIN Manufactures m ON m.id=p.id_manufactures";

    public static DataTable Orders() => Query($@"SELECT o.id, o.[Дата заказа],
        CONCAT(u.Фамилия,' ',u.Имя,' ',u.Отчество) AS [ФИО клиента], ISNULL(SUM(l.Количество*l.Цена),0) AS Итого
        FROM Orders_import o JOIN Users u ON u.id=o.id_user LEFT JOIN ({LinesSql}) l ON l.id_order=o.id
        GROUP BY o.id,o.[Дата заказа],u.Фамилия,u.Имя,u.Отчество ORDER BY o.[Дата заказа] DESC,o.id DESC");

    // Без номера получаем пустую таблицу той же структуры для корзины.
    public static DataTable OrderItems(int? id = null) {
        var rows = Query(LinesSql + " WHERE os.id_order=@id", ("@id", id));
        rows.Columns.Remove("id_order");
        rows.PrimaryKey = [rows.Columns["id"]!];
        rows.Columns.Add("Сумма", typeof(decimal), "Количество * Цена");
        return rows;
    }

    public static void Reprice(DataTable basket, DateTime date) {
        if (basket.Rows.Count == 0)
            return;
        var prices = Query($@"SELECT si.id, {PriceSql("@date")} FROM Stock_items si
            JOIN Products p ON p.id=si.id_tovar", ("@date", date));
        prices.PrimaryKey = [prices.Columns["id"]!];
        foreach (DataRow item in basket.Rows)
            item["Цена"] = prices.Rows.Find(item["id"])!["Цена"];
    }

    public static DataTable Products(int? id = null, string text = "", string category = "",
        bool descending = false, DateTime? date = null) => Query($@"
            SELECT p.id,p.[Наименование товара],p.Изображение,p.Состав,p.Описание,m.Производство,
            c.Категория,sub.Подкатегория,p.Цена AS Прайс,{PriceSql("@date")},
            (SELECT ISNULL(SUM(count),0) FROM Stock_items WHERE id_tovar=p.id) AS Всего
            FROM Products p JOIN Categories c ON c.id=p.id_category
            LEFT JOIN Subcategories sub ON sub.id=p.id_subcategory LEFT JOIN Manufactures m ON m.id=p.id_manufactures
            WHERE (@id IS NULL OR p.id=@id) AND (@cat='' OR c.Категория=@cat)
              AND (@text='' OR CHARINDEX(@text,p.[Наименование товара])>0 OR CHARINDEX(@text,p.Описание)>0)
            ORDER BY Цена {(descending ? "DESC" : "ASC")}, p.id",
            ("@id", id), ("@cat", category), ("@text", text), ("@date", date ?? DateTime.Today));

    public static int SaveOrder(int? customer, DateTime date, DataTable items, int? orderId = null) {
        using var db = new SqlConnection(Connection);
        db.Open();
        using var tx = db.BeginTransaction();
        using var header = Command(db, tx, orderId == null
            ? "INSERT INTO Orders_import ([Дата заказа],id_user) OUTPUT INSERTED.id VALUES (@date,@user)"
            : "SELECT id FROM Orders_import WITH (UPDLOCK) WHERE id=@id AND [Дата заказа]=@date",
            ("@date", date), ("@user", customer), ("@id", orderId));
        int id = (int)(header.ExecuteScalar() ?? throw new InvalidOperationException("Заказ изменён или удалён. Обновите список."));
        // При нехватке любой позиции вся операция откатится вместе со списанием пар.
        foreach (DataRow row in items.Rows) {
            using var line = Command(db, tx, @"
                UPDATE Stock_items SET count=count-@qty WHERE id=@stock AND @qty>0 AND count>=@qty;
                IF @@ROWCOUNT=0 THROW 50002, N'Недостаточно товара. Обновите каталог и уменьшите количество.', 1;
                UPDATE Order_stock SET Количество=Количество+@qty WHERE id_order=@id AND id_stock_items=@stock;
                IF @@ROWCOUNT=0 INSERT INTO Order_stock (id_order,id_stock_items,Количество) VALUES (@id,@stock,@qty)",
                ("@id", id), ("@stock", row["id"]), ("@qty", row["Количество"]));
            line.ExecuteNonQuery();
        }
        tx.Commit();
        return id;
    }

    public static void DeleteOrder(int id, int? stock = null) => Query(@"
        SET XACT_ABORT ON;
        BEGIN TRANSACTION;
        SELECT id FROM Orders_import WITH (UPDLOCK) WHERE id=@id;
        UPDATE si SET count=count+os.Количество FROM Stock_items si
        JOIN Order_stock os ON si.id=os.id_stock_items
        WHERE os.id_order=@id AND (@stock IS NULL OR si.id=@stock);
        DELETE FROM Order_stock WHERE id_order=@id AND (@stock IS NULL OR id_stock_items=@stock);
        DELETE FROM Orders_import WHERE id=@id AND NOT EXISTS (SELECT 1 FROM Order_stock WHERE id_order=@id);
        COMMIT;", ("@id", id), ("@stock", stock));
}
