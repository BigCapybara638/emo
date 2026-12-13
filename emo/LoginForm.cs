namespace emo;

public partial class LoginForm : Form
{
    public LoginForm()
    {
        InitializeComponent();
        Icon = Ui.Icon;
        picLogo.Image = Ui.Photo("Logo.png");
        Disposed += (_, _) => picLogo.Image.Dispose();
    }

    private void SignIn(object sender, EventArgs e)
    {
        var login = txtLogin.Text.Trim();
        if (login == "")
        {
            Ui.Warn("Введите логин или войдите как гость.");
            return;
        }
        var rows = DBHelper.Query(@"SELECT id,id_role,CONCAT(Фамилия,' ',Имя,' ',Отчество) AS ФИО
            FROM Users WHERE Логин=@login", ("@login", login)).Rows;
        if (rows.Count == 0)
        {
            Ui.Warn("Логин не найден. Проверьте написание и повторите вход.");
            return;
        }
        var row = rows[0];
        StartSession((int)row["id"], (int)row["id_role"], (string)row["ФИО"]);
    }

    private void GuestSignIn(object sender, EventArgs e) => StartSession(0, 0, "Гость");

    private void StartSession(int id, int role, string name)
    {
        (User.Id, User.Role, User.Name) = (id, role, name);
        Hide();
        try
        {
            Ui.Open(new MainWindow(Cart.Items));
        }
        finally
        {
            Cart.Items.Clear();
            (User.Id, User.Role, User.Name) = (0, 0, "Гость");
            txtLogin.Clear();
            Show();
            txtLogin.Focus();
        }
    }
}
