using System;
using System.Collections.Generic;

namespace TradeVibe.API.Models;

public partial class Category : BaseModel
{
    public int CategoryId { get; set; }

    public int? ParentCategoryId { get; set; }

    public string CategoryName { get; set; } = null!;

    public string? Slug { get; set; }

    public string? ImageUrl { get; set; }

    public int? DisplayOrder { get; set; }

    public virtual ICollection<Category> InverseParentCategory { get; set; } = new List<Category>();

    public virtual Category? ParentCategory { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    public static implicit operator Category?(string? v)
    {
        throw new NotImplementedException();
    }
}
