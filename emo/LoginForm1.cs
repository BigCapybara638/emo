using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace emo {
    public partial class LoginForm1 : Form {
        public LoginForm1() {
            InitializeComponent();
        }

        private void SignIn(object sender, EventArgs e) {
            DataTable users = DBHelper.FindUser(textBox1.Text.Trim());
            if (users.Rows.Count == 0) {
                MessageBox.Show(this, "Проверьте логин или войдите как гость.", "Логин не найден",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.SelectAll();
                return;
            }
            DataRow user = users.Rows[0];
            User.Id = (int)user["id"];
            User.Role = (int)user["id_role"];
            User.Name = (string)user["ФИО"];

            OpenCatalog();
        }

        private void SignInAsGuest(object sender, EventArgs e) {
            User.Reset();
            OpenCatalog();
        }

        private void OpenCatalog() {
            using MainWindow catalog = new MainWindow(DBHelper.CreateBasket1());
            Hide();
            catalog.ShowDialog();
            User.Reset();
            textBox1.Clear();
        }

    }
}
