using System.Globalization;
using AdventureWorks.Data.Context;
using AdventureWorks.Data.Entities;
using AdventureWorks.Services;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.WinForms;

public partial class Form1 : Form
{
    private const string ConnectionString =
        "server=127.0.0.1;port=3306;database=adventureworks_winforms;user=root;password=alan123456";

    private int? _selectedProductId;

    public Form1()
    {
        InitializeComponent();
        Load += Form1_Load;
        dgvProducts.SelectionChanged += DgvProducts_SelectionChanged;
        btnClear.Click += BtnClear_Click;
        btnSave.Click += BtnSave_Click;
        btnUpdate.Click += BtnUpdate_Click;
        btnDelete.Click += BtnDelete_Click;
        menuCategorias.Click += (_, _) =>
        {
            using CategoryForm form = new();
            form.ShowDialog(this);
            LoadSubcategories();
            LoadProducts();
            ClearForm();
        };
    }

    private AdventureWorksContext CreateContext()
    {
        DbContextOptionsBuilder<AdventureWorksContext> optionsBuilder = new();
        optionsBuilder.UseMySql(ConnectionString, ServerVersion.AutoDetect(ConnectionString));
        return new AdventureWorksContext(optionsBuilder.Options);
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        try
        {
            LoadSubcategories();
            LoadProducts();
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadSubcategories()
    {
        using AdventureWorksContext context = CreateContext();
        ProductService service = new(context);
        List<ProductSubcategory> subcategories = service.GetSubcategories();

        cmbSubcategory.DisplayMember = nameof(ProductSubcategory.Name);
        cmbSubcategory.ValueMember = nameof(ProductSubcategory.SubcategoryId);
        cmbSubcategory.DataSource = subcategories;
    }

    private void LoadProducts()
    {
        using AdventureWorksContext context = CreateContext();
        ProductService service = new(context);
        List<Product> products = service.GetAll();

        dgvProducts.DataSource = products.Select(p => new
        {
            p.ProductId,
            p.ProductNumber,
            p.Name,
            p.ListPrice,
            p.Stock,
            p.SubcategoryId,
            Subcategory = p.Subcategory.Name
        }).ToList();

        if (dgvProducts.Columns["SubcategoryId"] is not null)
        {
            dgvProducts.Columns["SubcategoryId"]!.Visible = false;
        }
    }

    private bool TryBuildProduct(out Product? product, int? existingId)
    {
        product = null;

        if (string.IsNullOrWhiteSpace(txtProductNumber.Text) || string.IsNullOrWhiteSpace(txtName.Text))
        {
            MessageBox.Show("Ingresa el código y el nombre del producto.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (!decimal.TryParse(txtListPrice.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal price) &&
            !decimal.TryParse(txtListPrice.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out price))
        {
            MessageBox.Show("Ingresa un precio válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (!int.TryParse(txtStock.Text.Trim(), out int stock))
        {
            MessageBox.Show("Ingresa un stock entero válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (cmbSubcategory.SelectedValue is not int subcategoryId)
        {
            MessageBox.Show("Selecciona una subcategoría.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        product = new Product
        {
            ProductNumber = txtProductNumber.Text.Trim(),
            Name = txtName.Text.Trim(),
            ListPrice = price,
            Stock = stock,
            SubcategoryId = subcategoryId
        };

        if (existingId.HasValue)
        {
            product.ProductId = existingId.Value;
        }

        return true;
    }

    private void DgvProducts_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvProducts.CurrentRow is null)
        {
            return;
        }

        object? idValue = dgvProducts.CurrentRow.Cells["ProductId"]?.Value;
        if (idValue is not int id)
        {
            return;
        }

        _selectedProductId = id;
        txtProductNumber.Text = dgvProducts.CurrentRow.Cells["ProductNumber"]?.Value?.ToString() ?? string.Empty;
        txtName.Text = dgvProducts.CurrentRow.Cells["Name"]?.Value?.ToString() ?? string.Empty;
        txtListPrice.Text = dgvProducts.CurrentRow.Cells["ListPrice"]?.Value?.ToString() ?? string.Empty;
        txtStock.Text = dgvProducts.CurrentRow.Cells["Stock"]?.Value?.ToString() ?? string.Empty;

        if (dgvProducts.CurrentRow.Cells["SubcategoryId"]?.Value is int subcategoryId)
        {
            cmbSubcategory.SelectedValue = subcategoryId;
        }
    }

    private void BtnClear_Click(object? sender, EventArgs e)
    {
        ClearForm();
    }

    private void ClearForm()
    {
        _selectedProductId = null;
        txtProductNumber.Clear();
        txtName.Clear();
        txtListPrice.Clear();
        txtStock.Clear();
        if (cmbSubcategory.Items.Count > 0)
        {
            cmbSubcategory.SelectedIndex = 0;
        }
        dgvProducts.ClearSelection();
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (!TryBuildProduct(out Product? newProduct, null) || newProduct is null)
        {
            return;
        }

        try
        {
            using AdventureWorksContext context = CreateContext();
            ProductService service = new(context);
            service.Add(newProduct);
            LoadProducts();
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Error al guardar", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnUpdate_Click(object? sender, EventArgs e)
    {
        if (!_selectedProductId.HasValue)
        {
            MessageBox.Show("Selecciona un producto de la tabla para actualizar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (!TryBuildProduct(out Product? updatedProduct, _selectedProductId.Value) || updatedProduct is null)
        {
            return;
        }

        try
        {
            using AdventureWorksContext context = CreateContext();
            ProductService service = new(context);
            service.Update(updatedProduct);
            LoadProducts();
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Error al actualizar", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (!_selectedProductId.HasValue)
        {
            MessageBox.Show("Selecciona un producto de la tabla para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult confirm = MessageBox.Show(
            "¿Seguro que deseas eliminar este producto?",
            "Confirmar",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
        {
            return;
        }

        try
        {
            using AdventureWorksContext context = CreateContext();
            ProductService service = new(context);
            service.Delete(_selectedProductId.Value);
            LoadProducts();
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Error al eliminar", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}