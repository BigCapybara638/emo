global using System.Data;
using Microsoft.Data.SqlClient;
namespace emo;
static class Program {
    [STAThread]
    static void Main() {
        System.Globalization.CultureInfo.CurrentCulture = new System.Globalization.CultureInfo("ru-RU");
        ApplicationConfiguration.Initialize();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        //Application.ThreadException += ShowError;
        Application.Run(new LoginForm());
    }
    //static void ShowError(object sender, ThreadExceptionEventArgs e) {
    //    string message = e.Exception.Message;
    //    if (e.Exception is SqlException error && error.Number < 50000)
    //        message = "Проверьте подключение к SQL Server и базу demo.";
    //    MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
    //}
}
static class User {
    public static int Id;
    public static int Role;
    public static string Name = "Гость";
    public static bool IsGuest() { return Id == 0; }
    public static bool IsAdmin() { return Role == 1; }
    public static bool IsStaff() { return IsAdmin() || Role == 2; }
    public static void Reset() {
        Id = Role = 0;
        Name = "Гость";
    }
}
