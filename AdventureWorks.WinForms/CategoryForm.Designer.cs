using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace AdventureWorks.WinForms;

partial class CategoryForm
{
    private System.ComponentModel.IContainer components = null;
    private DataGridView dgvCategories;
    private TextBox txtName;
    private Label lblName;
    private Button btnClear;
    private Button btnSave;
    private Button btnUpdate;
    private Button btnDelete;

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
        dgvCategories = new DataGridView();
        txtName = new TextBox();
        lblName = new Label();
        btnClear = new Button();
        btnSave = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
        SuspendLayout();

        dgvCategories.AllowUserToAddRows = false;
        dgvCategories.AllowUserToDeleteRows = false;
        dgvCategories.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvCategories.Location = new Point(20, 20);
        dgvCategories.MultiSelect = false;
        dgvCategories.Name = "dgvCategories";
        dgvCategories.ReadOnly = true;
        dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCategories.Size = new Size(560, 210);
        dgvCategories.TabIndex = 0;

        lblName.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblName.AutoSize = true;
        lblName.Location = new Point(20, 250);
        lblName.Name = "lblName";
        lblName.Text = "Nombre:";

        txtName.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        txtName.Location = new Point(90, 247);
        txtName.Name = "txtName";
        txtName.Size = new Size(490, 23);
        txtName.TabIndex = 1;

        btnClear.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnClear.Location = new Point(236, 290);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(80, 32);
        btnClear.TabIndex = 2;
        btnClear.Text = "Limpiar";
        btnClear.UseVisualStyleBackColor = true;

        btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnSave.Location = new Point(322, 290);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(80, 32);
        btnSave.TabIndex = 3;
        btnSave.Text = "Guardar";
        btnSave.UseVisualStyleBackColor = true;

        btnUpdate.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnUpdate.Location = new Point(408, 290);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(85, 32);
        btnUpdate.TabIndex = 4;
        btnUpdate.Text = "Actualizar";
        btnUpdate.UseVisualStyleBackColor = true;

        btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnDelete.Location = new Point(499, 290);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(81, 32);
        btnDelete.TabIndex = 5;
        btnDelete.Text = "Eliminar";
        btnDelete.UseVisualStyleBackColor = true;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(600, 340);
        Controls.Add(btnDelete);
        Controls.Add(btnUpdate);
        Controls.Add(btnSave);
        Controls.Add(btnClear);
        Controls.Add(txtName);
        Controls.Add(lblName);
        Controls.Add(dgvCategories);
        Name = "CategoryForm";
        Text = "Categorías - AdventureWorks";
        ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}