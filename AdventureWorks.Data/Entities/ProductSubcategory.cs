using System;
using System.Collections.Generic;

namespace AdventureWorks.Data.Entities;

public partial class ProductSubcategory
{
    public int SubcategoryId { get; set; }

    public int CategoryId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ProductCategory Category { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
