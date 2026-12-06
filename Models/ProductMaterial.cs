using System;
using System.Collections.Generic;

namespace Lab4_061226.Models;

public partial class ProductMaterial
{
    public string Name { get; set; } = null!;

    public int Id { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
