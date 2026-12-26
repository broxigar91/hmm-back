using HmmApp.Domain.Enums;

namespace HmmApp.Domain.Entities;

public partial class Product
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public string? Description { get; set; }

    public ProductType Type { get; set; }

    public virtual ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();

    public virtual ICollection<ShopList> ShopLists { get; set; } = new List<ShopList>();
}
