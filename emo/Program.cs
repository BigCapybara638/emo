using System.Data;
using System.Globalization;

namespace emo;

static class Program
{
    [STAThread]
    static void Main()
    {
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("ru-RU");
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

static class Cart
{
    public static readonly DataTable Items = Create();

    public static DataTable Create()
    {
        var t = new DataTable();
        t.PrimaryKey = [t.Columns.Add("id", typeof(int))];
        t.Columns.Add("Наименование товара");
        t.Columns.Add("Производство");
        t.Columns.Add("Размер", typeof(decimal));
        t.Columns.Add("Количество", typeof(int));
        t.Columns.Add("Цена", typeof(decimal));
        t.Columns.Add("Скидка", typeof(int));
        t.Columns.Add("Сумма", typeof(decimal), "Количество * Цена");
        return t;
    }
}

static class Ui
{
    public static readonly Icon Icon = new(Path.Combine(AppContext.BaseDirectory, "Resources", "icon.ico"));
    public static bool Ask(string text) => MessageBox.Show(text, "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    public static void Info(string text) => MessageBox.Show(text, "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
    public static void Warn(string text) => MessageBox.Show(text, "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static Image Photo(string name)
    {
        var root = Path.Combine(AppContext.BaseDirectory, "Resources");
        var path = Path.Combine(root, Path.GetFileName(name.Trim()));
        return Image.FromFile(File.Exists(path) ? path : Path.Combine(root, "picture.png"));
    }

    public static void Open(Form form)
    {
        using (form)
            form.ShowDialog(Form.ActiveForm);
    }

    public static DataRow? Selected(DataGridView grid) => (grid.CurrentRow?.DataBoundItem as DataRowView)?.Row;

    public static void ValidateQuantity(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        if (sender is NumericUpDown field && (!int.TryParse(field.Text, out int n) || n < 1 || n > field.Maximum))
        {
            Warn($"Введите целое число пар от 1 до {field.Maximum}.");
            field.Text = field.Value.ToString();
            e.Cancel = true;
        }
    }

    public static void FormatGrid(DataGridView grid)
    {
        foreach (DataGridViewColumn col in grid.Columns)
        {
            col.Visible = col.Name is not ("id" or "Скидка");
            col.DefaultCellStyle.Format = col.Name == "Размер" ? "0.#" : col.ValueType == typeof(decimal) ? "N2" : "";
            col.FillWeight = col.Name switch
            {
                "Наименование товара" => 270,
                "Размер" => 65,
                "Производство" => 135,
                _ => 100
            };
        }
    }
}
