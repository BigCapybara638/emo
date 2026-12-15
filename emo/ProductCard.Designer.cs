namespace emo;

partial class ProductCard
{
    private System.ComponentModel.IContainer components = null;
    private ToolTip tips;
    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private PictureBox photo;
    private Label title;
    private Label details;
    private Label price;
    private Label oldPrice;

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        tips = new ToolTip(components);
        photo = new PictureBox();
        title = new Label();
        details = new Label();
        price = new Label();
        oldPrice = new Label();
        ((System.ComponentModel.ISupportInitialize)photo).BeginInit();
        SuspendLayout();
        photo.Name = "photo";
        photo.Location = new Point(8, 8);
        photo.Size = new Size(130, 120);
        photo.SizeMode = PictureBoxSizeMode.Zoom;
        photo.TabStop = false;
        title.Name = "title";
        title.Location = new Point(150, 4);
        title.Size = new Size(710, 42);
        title.Font = new Font("Calibri", 11F, FontStyle.Bold);
        title.TextAlign = ContentAlignment.MiddleCenter;
        title.Text = "Производство | Наименование товара";
        details.Name = "details";
        details.Location = new Point(150, 50);
        details.Size = new Size(520, 86);
        details.Text = "Категория\r\nКоличество\r\nСостав";
        price.Name = "price";
        price.Font = new Font("Calibri", 13F, FontStyle.Bold);
        price.Location = new Point(680, 73);
        price.Size = new Size(180, 34);
        price.Text = "Цена";
        price.TextAlign = ContentAlignment.MiddleCenter;
        oldPrice.Name = "oldPrice";
        oldPrice.Font = new Font("Calibri", 10F, FontStyle.Strikeout);
        oldPrice.Location = new Point(680, 48);
        oldPrice.Size = new Size(180, 24);
        oldPrice.Text = "Цена до скидки";
        oldPrice.TextAlign = ContentAlignment.MiddleCenter;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        BorderStyle = BorderStyle.FixedSingle;
        Cursor = Cursors.Hand;
        Controls.Add(photo);
        Controls.Add(title);
        Controls.Add(details);
        Controls.Add(price);
        Controls.Add(oldPrice);
        Font = new Font("Calibri", 10F);
        Name = "ProductCard";
        Size = new Size(886, 144);
        ((System.ComponentModel.ISupportInitialize)photo).EndInit();
        tips.SetToolTip(this, "Открыть карточку товара.");
        tips.SetToolTip(photo, "Посмотреть модель и размеры.");
        tips.SetToolTip(title, "Открыть полное описание модели.");
        tips.SetToolTip(details, "Посмотреть остатки по размерам.");
        tips.SetToolTip(oldPrice, "Исходная цена из каталога.");
        ResumeLayout(false);
    }
}
