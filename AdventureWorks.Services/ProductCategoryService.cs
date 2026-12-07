using AdventureWorks.Data.Context;
using AdventureWorks.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Services;

public class ProductCategoryService
{
    private readonly AdventureWorksContext _context;

    public ProductCategoryService(AdventureWorksContext context)
    {
        _context = context;
    }

    public List<ProductCategory> GetAll()
    {
        return _context.ProductCategories
            .OrderBy(c => c.CategoryId)
            .ToList();
    }

    public void Add(ProductCategory category)
    {
        _context.ProductCategories.Add(category);
        _context.SaveChanges();
    }

    public void Update(ProductCategory category)
    {
        _context.ProductCategories.Update(category);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        ProductCategory? category = _context.ProductCategories.Find(id);
        if (category is not null)
        {
            _context.ProductCategories.Remove(category);
            _context.SaveChanges();
        }
    }
}