namespace AdventureWorks.WinForms;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private MenuStrip menuStrip1;
    private ToolStripMenuItem menuArchivo;
    private ToolStripMenuItem menuCategorias;
    private DataGridView dgvProducts;
    private TextBox txtProductNumber;
    private TextBox txtName;
    private TextBox txtListPrice;
    private TextBox txtStock;
    private ComboBox cmbSubcategory;
    private Button btnClear;
    private Button btnSave;
    private Button btnUpdate;
    private Button btnDelete;
    private Label lblProductNumber;
    private Label lblName;
    private Label lblListPrice;
    private Label lblStock;
    private Label lblSubcategory;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        menuStrip1 = new MenuStrip();
        menuArchivo = new ToolStripMenuItem();
        menuCategorias = new ToolStripMenuItem();
        dgvProducts = new DataGridView();
        txtProductNumber = new TextBox();
        txtName = new TextBox();
        txtListPrice = new TextBox();
        txtStock = new TextBox();
        cmbSubcategory = new ComboBox();
        btnClear = new Button();
        btnSave = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        lblProductNumber = new Label();
        lblName = new Label();
        lblListPrice = new Label();
        lblStock = new Label();
        lblSubcategory = new Label();
        menuStrip1.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
        SuspendLayout();

        menuStrip1.Items.AddRange(new ToolStripItem[] { menuArchivo });
        menuStrip1.Location = new Point(0, 0);
        menuStrip1.Name = "menuStrip1";
        menuStrip1.Size = new Size(800, 24);
        menuStrip1.TabIndex = 0;
        menuStrip1.Text = "menuStrip1";

        menuArchivo.DropDownItems.AddRange(new ToolStripItem[] { menuCategorias });
        menuArchivo.Name = "menuArchivo";
        menuArchivo.Size = new Size(60, 20);
        menuArchivo.Text = "Gestión";

        menuCategorias.Name = "menuCategorias";
        menuCategorias.Size = new Size(135, 22);
        menuCategorias.Text = "Categorías";

        dgvProducts.AllowUserToAddRows = false;
        dgvProducts.AllowUserToDeleteRows = false;
        dgvProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvProducts.Location = new Point(20, 35);
        dgvProducts.MultiSelect = false;
        dgvProducts.Name = "dgvProducts";
        dgvProducts.ReadOnly = true;
        dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvProducts.Size = new Size(760, 210);
        dgvProducts.TabIndex = 1;

        lblProductNumber.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblProductNumber.AutoSize = true;
        lblProductNumber.Location = new Point(20, 263);
        lblProductNumber.Name = "lblProductNumber";
        lblProductNumber.Text = "Código:";

        txtProductNumber.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        txtProductNumber.Location = new Point(120, 260);
        txtProductNumber.Name = "txtProductNumber";
        txtProductNumber.Size = new Size(200, 23);
        txtProductNumber.TabIndex = 2;

        lblName.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblName.AutoSize = true;
        lblName.Location = new Point(350, 263);
        lblName.Name = "lblName";
        lblName.Text = "Nombre:";

        txtName.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        txtName.Location = new Point(440, 260);
        txtName.Name = "txtName";
        txtName.Size = new Size(340, 23);
        txtName.TabIndex = 3;

        lblListPrice.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblListPrice.AutoSize = true;
        lblListPrice.Location = new Point(20, 301);
        lblListPrice.Name = "lblListPrice";
        lblListPrice.Text = "Precio:";

        txtListPrice.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        txtListPrice.Location = new Point(120, 298);
        txtListPrice.Name = "txtListPrice";
        txtListPrice.Size = new Size(200, 23);
        txtListPrice.TabIndex = 4;

        lblStock.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblStock.AutoSize = true;
        lblStock.Location = new Point(350, 301);
        lblStock.Name = "lblStock";
        lblStock.Text = "Stock:";

        txtStock.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        txtStock.Location = new Point(440, 298);
        txtStock.Name = "txtStock";
        txtStock.Size = new Size(120, 23);
        txtStock.TabIndex = 5;

        lblSubcategory.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblSubcategory.AutoSize = true;
        lblSubcategory.Location = new Point(20, 339);
        lblSubcategory.Name = "lblSubcategory";
        lblSubcategory.Text = "Subcategoría:";

        cmbSubcategory.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        cmbSubcategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbSubcategory.FormattingEnabled = true;
        cmbSubcategory.Location = new Point(120, 336);
        cmbSubcategory.Name = "cmbSubcategory";
        cmbSubcategory.Size = new Size(260, 23);
        cmbSubcategory.TabIndex = 6;

        btnClear.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnClear.Location = new Point(410, 380);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(90, 32);
        btnClear.TabIndex = 7;
        btnClear.Text = "Limpiar";
        btnClear.UseVisualStyleBackColor = true;

        btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnSave.Location = new Point(508, 380);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(90, 32);
        btnSave.TabIndex = 8;
        btnSave.Text = "Guardar";
        btnSave.UseVisualStyleBackColor = true;

        btnUpdate.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnUpdate.Location = new Point(606, 380);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(90, 32);
        btnUpdate.TabIndex = 9;
        btnUpdate.Text = "Actualizar";
        btnUpdate.UseVisualStyleBackColor = true;

        btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnDelete.Location = new Point(704, 380);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(76, 32);
        btnDelete.TabIndex = 10;
        btnDelete.Text = "Eliminar";
        btnDelete.UseVisualStyleBackColor = true;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 430);
        Controls.Add(btnDelete);
        Controls.Add(btnUpdate);
        Controls.Add(btnSave);
        Controls.Add(btnClear);
        Controls.Add(cmbSubcategory);
        Controls.Add(lblSubcategory);
        Controls.Add(txtStock);
        Controls.Add(lblStock);
        Controls.Add(txtListPrice);
        Controls.Add(lblListPrice);
        Controls.Add(txtName);
        Controls.Add(lblName);
        Controls.Add(txtProductNumber);
        Controls.Add(lblProductNumber);
        Controls.Add(dgvProducts);
        Controls.Add(menuStrip1);
        MainMenuStrip = menuStrip1;
        Name = "Form1";
        Text = "Productos - AdventureWorks";
        menuStrip1.ResumeLayout(false);
        menuStrip1.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}