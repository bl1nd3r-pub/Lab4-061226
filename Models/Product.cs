using System;
using System.Collections.Generic;

namespace Lab4_061226.Models;

public partial class Product
{
    public int Type { get; set; }

    public string Name { get; set; } = null!;

    public int Art { get; set; }

    public int MinPrice { get; set; }

    public int Material { get; set; }

    public int Id { get; set; }

    public virtual ProductMaterial MaterialNavigation { get; set; } = null!;

    public virtual ProductType TypeNavigation { get; set; } = null!;
}
