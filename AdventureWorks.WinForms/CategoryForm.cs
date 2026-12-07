using AdventureWorks.Data.Context;
using AdventureWorks.Data.Entities;
using AdventureWorks.Services;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.WinForms;

public partial class CategoryForm : Form
{
    private const string ConnectionString =
        "server=127.0.0.1;port=3306;database=adventureworks_winforms;user=root;password=alan123456";

    private int? _selectedCategoryId;

    public CategoryForm()
    {
        InitializeComponent();
        Load += CategoryForm_Load;
        dgvCategories.SelectionChanged += DgvCategories_SelectionChanged;
        btnClear.Click += BtnClear_Click;
        btnSave.Click += BtnSave_Click;
        btnUpdate.Click += BtnUpdate_Click;
        btnDelete.Click += BtnDelete_Click;
    }

    private AdventureWorksContext CreateContext()
    {
        DbContextOptionsBuilder<AdventureWorksContext> optionsBuilder = new();
        optionsBuilder.UseMySql(ConnectionString, ServerVersion.AutoDetect(ConnectionString));
        return new AdventureWorksContext(optionsBuilder.Options);
    }

    private void CategoryForm_Load(object? sender, EventArgs e)
    {
        try
        {
            LoadCategories();
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadCategories()
    {
        using AdventureWorksContext context = CreateContext();
        ProductCategoryService service = new(context);
        List<ProductCategory> categories = service.GetAll();

        dgvCategories.DataSource = categories.Select(c => new
        {
            c.CategoryId,
            c.Name
        }).ToList();
    }

    private void DgvCategories_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvCategories.CurrentRow is null)
        {
            return;
        }

        if (dgvCategories.CurrentRow.Cells["CategoryId"]?.Value is not int id)
        {
            return;
        }

        _selectedCategoryId = id;
        txtName.Text = dgvCategories.CurrentRow.Cells["Name"]?.Value?.ToString() ?? string.Empty;
    }

    private void BtnClear_Click(object? sender, EventArgs e)
    {
        ClearForm();
    }

    private void ClearForm()
    {
        _selectedCategoryId = null;
        txtName.Clear();
        dgvCategories.ClearSelection();
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            MessageBox.Show("Ingresa el nombre de la categoría.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using AdventureWorksContext context = CreateContext();
            ProductCategoryService service = new(context);
            service.Add(new ProductCategory { Name = txtName.Text.Trim() });
            LoadCategories();
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Error al guardar", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnUpdate_Click(object? sender, EventArgs e)
    {
        if (!_selectedCategoryId.HasValue)
        {
            MessageBox.Show("Selecciona una categoría para actualizar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            MessageBox.Show("Ingresa el nombre de la categoría.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using AdventureWorksContext context = CreateContext();
            ProductCategoryService service = new(context);
            service.Update(new ProductCategory
            {
                CategoryId = _selectedCategoryId.Value,
                Name = txtName.Text.Trim()
            });
            LoadCategories();
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Error al actualizar", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (!_selectedCategoryId.HasValue)
        {
            MessageBox.Show("Selecciona una categoría para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult confirm = MessageBox.Show(
            "¿Seguro que deseas eliminar esta categoría?",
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
            ProductCategoryService service = new(context);
            service.Delete(_selectedCategoryId.Value);
            LoadCategories();
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Error al eliminar", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}