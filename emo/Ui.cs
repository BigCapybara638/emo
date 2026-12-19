namespace emo;
static class Ui {
    static readonly string Root = Path.Combine(AppContext.BaseDirectory, "Resources");
    static readonly Icon Icon = new Icon(Path.Combine(Root, "icon.ico"));
    public static bool Ask(string text) {
        DialogResult answer = MessageBox.Show(text, "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        return answer == DialogResult.Yes;
    }
    public static void Setup(Control control, ToolTip tips) {
        if (control is Form form) form.Icon = Icon;
        if (control is DataGridView grid) grid.DataBindingComplete += FormatGrid;
        tips.ShowAlways = true;
        control.Tag = tips;
        if (!string.IsNullOrEmpty(tips.GetToolTip(control))) {
            control.MouseEnter += ShowTip;
            control.MouseLeave += HideTip;
        }
        if (control is NumericUpDown) control.TextChanged += CheckQuantity;
        foreach (Control child in control.Controls) Setup(child, tips);
    }
    static void ShowTip(object? sender, EventArgs e) {
        Control control = (Control)sender!;
        ToolTip tips = (ToolTip)control.Tag!;
        Point point = control.PointToClient(Cursor.Position);
        tips.Show(tips.GetToolTip(control), control, point.X + 12, point.Y + 22, 6000);
    }
    static void HideTip(object? sender, EventArgs e) {
        Control control = (Control)sender!;
        ToolTip tips = (ToolTip)control.Tag!;
        tips.Hide(control);
    }
    static void CheckQuantity(object? sender, EventArgs e) {
        NumericUpDown box = (NumericUpDown)sender!;
        if (box.Text == "") return;
        ToolTip tips = (ToolTip)box.Tag!;
        bool valid = int.TryParse(box.Text, out int quantity);
        if (!valid || quantity < 1 || quantity > box.Maximum)
            tips.Show($"Введите целое число от 1 до {box.Maximum}.", box, 0, box.Height, 3000);
    }
    public static void Photo(PictureBox box, string name) {
        string path = Path.Combine(Root, Path.GetFileName(name.Trim()));
        if (!File.Exists(path)) path = Path.Combine(Root, "picture.png");
        box.Image = Image.FromFile(path);
        box.Disposed += DisposePhoto;
    }
    static void DisposePhoto(object? sender, EventArgs e) { if (sender is PictureBox box) box.Image?.Dispose(); }
    public static DataRow? Selected(DataGridView grid) {
        DataRowView? selected = grid.CurrentRow?.DataBoundItem as DataRowView;
        return selected?.Row;
    }
    static void FormatGrid(object? sender, DataGridViewBindingCompleteEventArgs e) {
        if (sender is not DataGridView grid) return;
        foreach (DataGridViewColumn column in grid.Columns) {
            if (column.Name == "id") column.Visible = false;
            if (column.ValueType == typeof(decimal)) column.DefaultCellStyle.Format = "N2";
            if (column.Name == "Цена") column.HeaderText = "Цена за пару";
            if (column.Name == "Итого") column.HeaderText = "Итого, ₽";
            if (column.Name == "Наименование товара") column.FillWeight = 270;
            if (column.Name == "Производство") column.FillWeight = 135;
            if (column.Name == "Размер") {
                column.DefaultCellStyle.Format = "0.#";
                column.FillWeight = 65;
            }
        }
    }
}
