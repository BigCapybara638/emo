namespace emo;

public partial class LoginForm : Form
{
    public LoginForm()
    {
        InitializeComponent();
        Icon = Ui.Icon;
        Ui.Hints(this, tips);
        Ui.Photo(picLogo, "Logo.png");
    }

    private void SignIn(object sender, EventArgs e)
    {
        var rows = DBHelper.Query(@"SELECT id,id_role,CONCAT(Фамилия,' ',Имя,' ',Отчество) AS ФИО
            FROM Users WHERE Логин=@login", ("@login", txtLogin.Text.Trim())).Rows;
        if (rows.Count == 0)
        {
            MessageBox.Show(this, "Логин не найден. Проверьте написание или войдите как гость.",
                "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtLogin.Focus();
            txtLogin.SelectAll();
            return;
        }
        var row = rows[0];
        StartSession((int)row["id"], (int)row["id_role"], (string)row["ФИО"]);
    }

    private void GuestSignIn(object sender, EventArgs e) => StartSession(0, 0, "Гость");

    private void StartSession(int id, int role, string name)
    {
        (User.Id, User.Role, User.Name) = (id, role, name);
        using var catalog = new MainWindow(DBHelper.OrderItems());
        Hide();
        catalog.ShowDialog();
        (User.Id, User.Role, User.Name) = (0, 0, "Гость");
        txtLogin.Clear();
        Show();
        txtLogin.Focus();
    }
}
