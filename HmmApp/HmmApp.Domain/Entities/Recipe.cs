using System;
using System.Collections.Generic;

namespace HmmApp.Domain.Entities;

public partial class Recipe
{
    public long Id { get; set; }

    public string? Name { get; set; }

    public string? Elaoration { get; set; }

    public virtual ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();
}
