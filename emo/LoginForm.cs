namespace emo;
public partial class LoginForm : Form {
    public LoginForm() {
        InitializeComponent();
        Ui.Setup(this, tips);
        Ui.Photo(picLogo, "Logo.png");
    }
    void SignIn(object? sender, EventArgs e) {
        DataTable users = DBHelper.FindUser(txtLogin.Text.Trim());
        if (users.Rows.Count == 0) {
            MessageBox.Show(this, "Проверьте логин или войдите как гость.", "Логин не найден",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtLogin.SelectAll();
            return;
        }
        DataRow user = users.Rows[0];
        User.Id = (int)user["id"];
        User.Role = (int)user["id_role"];
        User.Name = (string)user["ФИО"];
        OpenCatalog();
    }
    void GuestSignIn(object? sender, EventArgs e) {
        User.Reset();
        OpenCatalog();
    }
    void OpenCatalog() {
        using MainWindow catalog = new MainWindow(DBHelper.CreateBasket());
        Hide();
        catalog.ShowDialog();
        User.Reset();
        txtLogin.Clear();
        Show();
        txtLogin.Focus();
    }
}
