using System.Drawing;
using System.Windows.Forms;

namespace emo;

partial class LoginForm {
    private System.ComponentModel.IContainer components = null;
    private ToolTip tips;

    protected override void Dispose(bool disposing) {
        if (disposing && (components != null)) {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent() {
        components = new System.ComponentModel.Container();
        tips = new ToolTip(components);
        picLogo = new PictureBox();
        lblHint = new Label();
        txtLogin = new TextBox();
        btnEnter = new Button();
        btnGuest = new Button();
        lblGuestHint = new Label();
        ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
        SuspendLayout();
        picLogo.Location = new Point(210, 10);
        picLogo.Name = "picLogo";
        picLogo.Size = new Size(100, 100);
        picLogo.SizeMode = PictureBoxSizeMode.Zoom;
        picLogo.TabIndex = 0;
        picLogo.TabStop = false;
        lblHint.AutoSize = true;
        lblHint.Location = new Point(60, 125);
        lblHint.Name = "lblHint";
        lblHint.Size = new Size(200, 19);
        lblHint.TabIndex = 1;
        lblHint.Text = "Введите логин (без пароля)";
        txtLogin.Location = new Point(60, 152);
        txtLogin.Name = "txtLogin";
        txtLogin.Size = new Size(400, 26);
        txtLogin.TabIndex = 2;
        btnEnter.BackColor = Color.FromArgb(112, 178, 175);
        btnEnter.Location = new Point(60, 200);
        btnEnter.Name = "btnEnter";
        btnEnter.Size = new Size(190, 44);
        btnEnter.TabIndex = 3;
        btnEnter.Text = "Войти";
        btnEnter.UseVisualStyleBackColor = false;
        btnEnter.Click += SignIn;
        btnGuest.BackColor = Color.FromArgb(210, 246, 231);
        btnGuest.Location = new Point(270, 200);
        btnGuest.Name = "btnGuest";
        btnGuest.Size = new Size(190, 44);
        btnGuest.TabIndex = 4;
        btnGuest.Text = "Войти как гость";
        btnGuest.UseVisualStyleBackColor = false;
        btnGuest.Click += GuestSignIn;
        lblGuestHint.AutoSize = true;
        lblGuestHint.Location = new Point(60, 265);
        lblGuestHint.Name = "lblGuestHint";
        lblGuestHint.Size = new Size(320, 19);
        lblGuestHint.TabIndex = 5;
        lblGuestHint.Text = "Гость может только просматривать каталог товаров.";
        AcceptButton = btnEnter;
        BackColor = Color.White;
        ClientSize = new Size(520, 300);
        Controls.Add(lblGuestHint);
        Controls.Add(btnGuest);
        Controls.Add(btnEnter);
        Controls.Add(txtLogin);
        Controls.Add(lblHint);
        Controls.Add(picLogo);
        Font = new Font("Calibri", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Чудо Обувь — Авторизация";
        ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
        tips.SetToolTip(txtLogin, "Введите логин из списка пользователей. Пароль не нужен.");
        tips.SetToolTip(btnEnter, "Открыть каталог и функции своей роли.");
        tips.SetToolTip(btnGuest, "Просмотр, поиск и фильтрация без оформления заказов.");
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private PictureBox picLogo;
    private Label lblHint;
    private TextBox txtLogin;
    private Button btnEnter;
    private Button btnGuest;
    private Label lblGuestHint;
}
