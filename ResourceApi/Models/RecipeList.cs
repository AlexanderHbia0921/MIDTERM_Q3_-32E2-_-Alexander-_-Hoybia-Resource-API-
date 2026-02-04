namespace ResourceApi.Models
{
    public record RecipeList(int Id, string Title, string Instructions, List<IngredientDto> Ingredients);
}
