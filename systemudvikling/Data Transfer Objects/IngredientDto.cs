using systemudvikling.Models;

namespace systemudvikling.Repositories
{
    public class IngredientDto
    {
        public required int Id { get; init; }
        public required string Name { get; init; }
        public required int UnitId { get; init; }
        public required bool ContainsAlcohol { get; init; }
        public required IStockStore Store { get; init; }
    }
}