using System;
using System.Collections.Generic;

namespace HmmApp.Domain.Entities;

public partial class RecipeIngredient
{
    public long RecipeId { get; set; }

    public long IngredientId { get; set; }

    public int? Grams { get; set; }

    public int? Units { get; set; }

    public virtual Product Ingredient { get; set; } = null!;

    public virtual Recipe Recipe { get; set; } = null!;
}
