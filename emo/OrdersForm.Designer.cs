using System.Drawing;
using System.Windows.Forms;

namespace emo;

partial class OrdersForm
{
    private System.ComponentModel.IContainer components = null;
    private DataGridView orders;
    private DataGridView items;
    private DateTimePicker date;
    private Button add;
    private Button delete;
    private Button save;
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
        orders = new DataGridView();
        items = new DataGridView();
        date = new DateTimePicker();
        add = new Button();
        delete = new Button();
        save = new Button();
        remove = new Button();
        back = new Button();
        ((System.ComponentModel.ISupportInitialize)orders).BeginInit();
        ((System.ComponentModel.ISupportInitialize)items).BeginInit();
        SuspendLayout();
        orders.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        orders.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        orders.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 246, 231);
        orders.DefaultCellStyle.SelectionForeColor = Color.Black;
        orders.AllowUserToAddRows = false;
        orders.AllowUserToDeleteRows = false;
        orders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        orders.BackgroundColor = SystemColors.Window;
        orders.ColumnHeadersHeight = 29;
        orders.Location = new Point(15, 15);
        orders.MultiSelect = false;
        orders.SelectionChanged += ShowItems;
        orders.Name = "orders";
        orders.ReadOnly = true;
        orders.RowHeadersVisible = false;
        orders.RowHeadersWidth = 51;
        orders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        orders.Size = new Size(930, 200);
        orders.TabIndex = 0;
        items.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        items.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        items.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 246, 231);
        items.DefaultCellStyle.SelectionForeColor = Color.Black;
        items.AllowUserToAddRows = false;
        items.AllowUserToDeleteRows = false;
        items.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        items.BackgroundColor = SystemColors.Window;
        items.ColumnHeadersHeight = 29;
        items.Location = new Point(15, 225);
        items.MultiSelect = false;
        items.Name = "items";
        items.ReadOnly = true;
        items.RowHeadersVisible = false;
        items.RowHeadersWidth = 51;
        items.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        items.Size = new Size(930, 190);
        items.TabIndex = 1;
        date.Format = DateTimePickerFormat.Short;
        date.Location = new Point(340, 430);
        date.Name = "date";
        date.Size = new Size(120, 28);
        date.TabIndex = 2;
        add.BackColor = Color.FromArgb(112, 178, 175);
        add.Location = new Point(15, 425);
        add.Name = "add";
        add.Size = new Size(150, 38);
        add.TabIndex = 3;
        add.Text = "Добавить заказ";
        add.UseVisualStyleBackColor = false;
        delete.BackColor = Color.FromArgb(210, 246, 231);
        delete.Location = new Point(175, 425);
        delete.Name = "delete";
        delete.Size = new Size(150, 38);
        delete.TabIndex = 4;
        delete.Text = "Удалить заказ";
        delete.UseVisualStyleBackColor = false;
        save.BackColor = Color.FromArgb(112, 178, 175);
        save.Location = new Point(470, 425);
        save.Name = "save";
        save.Size = new Size(135, 38);
        save.TabIndex = 5;
        save.Text = "Сохранить дату";
        save.UseVisualStyleBackColor = false;
        remove.BackColor = Color.FromArgb(210, 246, 231);
        remove.Location = new Point(615, 425);
        remove.Name = "remove";
        remove.Size = new Size(175, 38);
        remove.TabIndex = 6;
        remove.Text = "Удалить позицию";
        remove.UseVisualStyleBackColor = false;
        back.BackColor = Color.FromArgb(210, 246, 231);
        back.Location = new Point(845, 425);
        back.DialogResult = DialogResult.Cancel;
        back.Name = "back";
        back.Size = new Size(100, 38);
        back.TabIndex = 7;
        back.Text = "Назад";
        back.UseVisualStyleBackColor = false;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        ClientSize = new Size(960, 480);
        Controls.Add(orders);
        Controls.Add(items);
        Controls.Add(date);
        Controls.Add(add);
        Controls.Add(delete);
        Controls.Add(save);
        Controls.Add(remove);
        Controls.Add(back);
        Font = new Font("Calibri", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "OrdersForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Чудо Обувь — Заказы";
        ((System.ComponentModel.ISupportInitialize)orders).EndInit();
        ((System.ComponentModel.ISupportInitialize)items).EndInit();
        ResumeLayout(false);
    }
}
