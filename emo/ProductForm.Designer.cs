using System.Drawing;
using System.Windows.Forms;

namespace emo;

partial class ProductForm
{
    private System.ComponentModel.IContainer components = null;
    private ToolTip tips;
    private PictureBox photo;
    private Label details;
    private Panel infoPanel;
    private Label lblSize;
    private ComboBox size;
    private Label lblCount;
    private NumericUpDown count;
    private Button add;
    private Button close;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        tips = new ToolTip(components);
        photo = new PictureBox();
        infoPanel = new Panel();
        details = new Label();
        lblSize = new Label();
        size = new ComboBox();
        lblCount = new Label();
        count = new NumericUpDown();
        add = new Button();
        close = new Button();
        ((System.ComponentModel.ISupportInitialize)photo).BeginInit();
        SuspendLayout();
        photo.Location = new Point(20, 20);
        photo.Name = "photo";
        photo.Size = new Size(240, 240);
        photo.SizeMode = PictureBoxSizeMode.Zoom;
        photo.TabIndex = 0;
        photo.TabStop = false;
        details.AutoSize = true;
        details.Name = "details";
        details.Font = new Font("Calibri", 11F, FontStyle.Bold);
        details.MaximumSize = new Size(425, 0);
        details.Text = "Данные товара";
        infoPanel.Controls.Add(details);
        infoPanel.AutoScroll = true;
        infoPanel.Location = new Point(280, 15);
        infoPanel.Name = "infoPanel";
        infoPanel.Size = new Size(460, 370);
        infoPanel.TabIndex = 1;
        lblSize.Location = new Point(20, 410);
        lblSize.Name = "lblSize";
        lblSize.Size = new Size(80, 24);
        lblSize.TabIndex = 2;
        lblSize.Text = "Размер:";
        size.DisplayMember = "Размер";
        size.ValueMember = "Доступно";
        size.FormattingEnabled = true;
        size.FormatString = "0.#";
        size.DropDownStyle = ComboBoxStyle.DropDownList;
        size.Location = new Point(105, 407);
        size.Name = "size";
        size.Size = new Size(230, 26);
        size.TabIndex = 3;
        lblCount.Location = new Point(365, 410);
        lblCount.Name = "lblCount";
        lblCount.Size = new Size(90, 24);
        lblCount.TabIndex = 4;
        lblCount.Text = "Количество:";
        count.Location = new Point(475, 407);
        count.Minimum = 1;
        count.Name = "count";
        count.Size = new Size(70, 26);
        count.TabIndex = 5;
        count.Value = 1;
        add.BackColor = Color.FromArgb(112, 178, 175);
        add.Location = new Point(20, 450);
        add.Click += AddItem;
        add.Name = "add";
        add.Size = new Size(200, 40);
        add.TabIndex = 6;
        add.Text = "Добавить в заказ";
        add.UseVisualStyleBackColor = false;
        close.BackColor = Color.FromArgb(210, 246, 231);
        close.Location = new Point(600, 450);
        close.DialogResult = DialogResult.Cancel;
        close.Name = "close";
        close.Size = new Size(140, 40);
        close.TabIndex = 7;
        close.Text = "Назад";
        close.UseVisualStyleBackColor = false;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        ClientSize = new Size(760, 500);
        Controls.Add(photo);
        Controls.Add(infoPanel);
        Controls.Add(lblSize);
        Controls.Add(size);
        Controls.Add(lblCount);
        Controls.Add(count);
        Controls.Add(add);
        Controls.Add(close);
        Font = new Font("Calibri", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "ProductForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Чудо Обувь — Карточка товара";
        ((System.ComponentModel.ISupportInitialize)photo).EndInit();
        tips.SetToolTip(size, "Размеры в наличии с учётом выбранных пар.");
        tips.SetToolTip(count, "Укажите целое число пар в пределах остатка.");
        tips.SetToolTip(add, "Добавить выбранный размер и количество в заказ.");
        tips.SetToolTip(close, "Вернуться в каталог.");
        tips.SetToolTip(photo, "Фотография выбранной модели.");
        ResumeLayout(false);
    }
}
