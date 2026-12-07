using AdventureWorks.Data.Context;
using AdventureWorks.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Services;

public class ProductService
{
    private readonly AdventureWorksContext _context;

    public ProductService(AdventureWorksContext context)
    {
        _context = context;
    }

    public List<Product> GetAll()
    {
        return _context.Products
            .Include(p => p.Subcategory)
                .ThenInclude(s => s.Category)
            .OrderBy(p => p.ProductId)
            .ToList();
    }

    public List<ProductSubcategory> GetSubcategories()
    {
        return _context.ProductSubcategories
            .OrderBy(s => s.Name)
            .ToList();
    }

    public Product? GetById(int id)
    {
        return _context.Products.FirstOrDefault(p => p.ProductId == id);
    }

    public void Add(Product product)
    {
        _context.Products.Add(product);
        _context.SaveChanges();
    }

    public void Update(Product product)
    {
        _context.Products.Update(product);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        Product? product = _context.Products.Find(id);
        if (product is not null)
        {
            _context.Products.Remove(product);
            _context.SaveChanges();
        }
    }
}