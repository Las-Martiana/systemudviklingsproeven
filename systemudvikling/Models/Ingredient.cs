namespace systemudvikling.Models
{
    public interface IStockStore
    {
        Task<decimal> GetStock(int ingredientId);
        Task<bool> Consume(int ingredientId, int amount);
    }
    public class Ingredient
    {
        private readonly IStockStore _store;
        public int Id { get; init; }
        public string Name { get; set; }
        public int? UnitId { get; set; }
        public string? UnitLabel { get; init; }
        public bool ContainsAlcohol { get; set; }


        public Ingredient(int id, string name, int? unitId, bool containsAlcohol, IStockStore store)
        {
            Id = id;
            Name = name;
            UnitId = unitId;
            ContainsAlcohol = containsAlcohol;
            _store = store;
        }

        public async Task<decimal> GetStock()
        {
            return await _store.GetStock(Id);
        }

        public async Task<bool> Consume(int amount)
        {
            return await _store.Consume(Id, amount);
        }
    }
}
