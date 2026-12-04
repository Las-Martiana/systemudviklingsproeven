namespace systemudvikling.Models
{
    public interface IStockStore
    {
        int GetStock(int ingredientId);
    }
    public class Ingredient
    {
        private readonly IStockStore _store;
        public int Id { get; init; }
        public string Name { get; set; }
        public int UnitId { get; set; }
        public bool ContainsAlcohol { get; set; }


        public Ingredient(int id, string name, int unitId, bool containsAlcohol, IStockStore store)
        {
            Id = id;
            Name = name;
            UnitId = unitId;
            ContainsAlcohol = containsAlcohol;
            _store = store;
        }

        public int GetStock()
        {
            return _store.GetStock(Id);
        }
    }
}
