namespace emo;

public partial class LoginForm : Form
{
    public LoginForm()
    {
        InitializeComponent();
        Icon = Ui.Icon;
        Ui.Hints(this, (txtLogin, "Введите логин из списка пользователей. Пароль не нужен."),
            (btnEnter, "Открыть каталог и функции своей роли."), (btnGuest, "Просмотр, поиск и фильтрация без оформления заказов."));
        Ui.Photo(picLogo, "Logo.png");
    }

    private void SignIn(object sender, EventArgs e)
    {
        var login = txtLogin.Text.Trim();
        if (login == "")
            throw new InvalidOperationException("Введите логин или войдите как гость.");
        var rows = DBHelper.Query(@"SELECT id,id_role,CONCAT(Фамилия,' ',Имя,' ',Отчество) AS ФИО
            FROM Users WHERE Логин=@login", ("@login", login)).Rows;
        if (rows.Count == 0)
            throw new InvalidOperationException("Логин не найден. Проверьте написание и повторите вход.");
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
            Ui.Open(new MainWindow(DBHelper.OrderItems()));
        }
        finally
        {
            (User.Id, User.Role, User.Name) = (0, 0, "Гость");
            txtLogin.Clear();
            Show();
            txtLogin.Focus();
        }
    }
}
