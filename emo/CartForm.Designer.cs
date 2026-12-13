using System.Drawing;
using System.Windows.Forms;

namespace emo;

partial class CartForm
{
    private System.ComponentModel.IContainer components = null;
    private DataGridView grid;
    private Label total;
    private Button confirm;
    private Button cancel;
    private ComboBox customer;
    private DateTimePicker date;
    private Button choose;
    private NumericUpDown quantity;
    private Button change;
    private Button remove;
    private Button back;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        grid = new DataGridView();
        total = new Label();
        confirm = new Button();
        cancel = new Button();
        back = new Button();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        SuspendLayout();
        remove = new Button();
        remove.Click += RemoveItem;
        remove.Name = "remove";
        remove.Location = new Point(705, 350);
        remove.Size = new Size(190, 38);
        remove.Text = "Удалить позицию";
        remove.BackColor = Color.FromArgb(210, 246, 231);
        change = new Button();
        change.Click += ChangeQuantity;
        change.Name = "change";
        change.Location = new Point(500, 350);
        change.Size = new Size(195, 38);
        change.Text = "Применить количество";
        change.BackColor = Color.FromArgb(210, 246, 231);
        quantity = new NumericUpDown();
        quantity.Name = "quantity";
        quantity.Location = new Point(400, 355);
        quantity.Size = new Size(90, 28);
        choose = new Button();
        choose.Name = "choose";
        choose.Location = new Point(650, 10);
        choose.Size = new Size(245, 38);
        choose.Text = "Добавить товар из каталога";
        choose.BackColor = Color.FromArgb(210, 246, 231);
        date = new DateTimePicker();
        date.Name = "date";
        date.Location = new Point(470, 15);
        date.Size = new Size(145, 28);
        customer = new ComboBox();
        customer.Name = "customer";
        customer.Location = new Point(15, 15);
        customer.Size = new Size(440, 28);
        date.Format = DateTimePickerFormat.Short;
        customer.DisplayMember = "ФИО";
        customer.ValueMember = "id";
        customer.DropDownStyle = ComboBoxStyle.DropDownList;
        quantity.Minimum = 1;
        quantity.Maximum = int.MaxValue;
        grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 246, 231);
        grid.DefaultCellStyle.SelectionForeColor = Color.Black;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = SystemColors.Window;
        grid.Location = new Point(15, 60);
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.Size = new Size(880, 280);
        grid.TabIndex = 0;
        total.Font = new Font("Calibri", 14F, FontStyle.Bold);
        total.Location = new Point(15, 355);
        total.Name = "total";
        total.Size = new Size(370, 34);
        total.TabIndex = 1;
        total.Text = "Итого: 0,00 ₽";
        confirm.BackColor = Color.FromArgb(112, 178, 175);
        confirm.Location = new Point(15, 400);
        confirm.Click += ConfirmOrder;
        confirm.Name = "confirm";
        confirm.Size = new Size(190, 40);
        confirm.TabIndex = 2;
        confirm.Text = "Подтвердить заказ";
        confirm.UseVisualStyleBackColor = false;
        cancel.BackColor = Color.FromArgb(210, 246, 231);
        cancel.Location = new Point(215, 400);
        cancel.DialogResult = DialogResult.Abort;
        cancel.Name = "cancel";
        cancel.Size = new Size(190, 40);
        cancel.TabIndex = 3;
        cancel.Text = "Отказаться от заказа";
        cancel.UseVisualStyleBackColor = false;
        back.BackColor = Color.FromArgb(210, 246, 231);
        back.Location = new Point(795, 400);
        back.DialogResult = DialogResult.Cancel;
        back.Name = "back";
        back.Size = new Size(100, 40);
        back.TabIndex = 4;
        back.Text = "Назад";
        back.UseVisualStyleBackColor = false;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        ClientSize = new Size(910, 460);
        Controls.Add(customer);
        Controls.Add(date);
        Controls.Add(choose);
        Controls.Add(quantity);
        Controls.Add(change);
        Controls.Add(remove);
        Controls.Add(grid);
        Controls.Add(total);
        Controls.Add(confirm);
        Controls.Add(cancel);
        Controls.Add(back);
        Font = new Font("Calibri", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "CartForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Чудо Обувь — Корзина";
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
    }
}
