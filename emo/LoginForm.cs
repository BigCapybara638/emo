namespace emo;

public partial class LoginForm : Form {
    public LoginForm() {
        InitializeComponent();
        Ui.Setup(this, tips);
        Ui.Photo(picLogo, "Logo.png");
    }

    private void SignIn(object sender, EventArgs e) {
        User.Reset();
        if (sender == btnEnter) {
            var rows = DBHelper.Query(DBHelper.Users + "WHERE Логин=@login", ("@login", txtLogin.Text.Trim())).Rows;
            if (rows.Count == 0) {
                MessageBox.Show(this, "Проверьте логин или войдите как гость.", "Логин не найден", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLogin.SelectAll();
                return;
            }
            var row = rows[0];
            User.Id = (int)row["id"];
            User.Role = (int)row["id_role"];
            User.Name = (string)row["ФИО"];
        }
        using var catalog = new MainWindow(DBHelper.OrderItems());
        Hide();
        catalog.ShowDialog();
        User.Reset();
        txtLogin.Clear();
        Show();
        txtLogin.Focus();
    }
}
