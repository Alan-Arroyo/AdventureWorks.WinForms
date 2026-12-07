using System;
using System.Collections.Generic;

namespace AdventureWorks.Data.Entities;

public partial class Product
{
    public int ProductId { get; set; }

    public int SubcategoryId { get; set; }

    public string ProductNumber { get; set; } = null!;

    public string Name { get; set; } = null!;

    public decimal ListPrice { get; set; }

    public int Stock { get; set; }

    public virtual ProductSubcategory Subcategory { get; set; } = null!;
}
