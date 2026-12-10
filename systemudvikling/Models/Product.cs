namespace systemudvikling.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Price { get; set; }
        public int ProductCategoryId { get; set; }
        public List<ProductIngredient> Ingredients { get; set; } = new();
        public bool ContainsAlcohol
        {
            get
            {
                foreach (ProductIngredient pi in Ingredients)
                {
                    if (pi.ContainsAlcohol)
                    {
                        return true;
                    }
                }
                return false;
            }
        }

        public async Task<Dictionary<int, bool>> Consume()
        {
            Dictionary<int, bool> result = new();

            foreach (ProductIngredient pi in Ingredients)
            {
                if (pi.Ingredient == null)
                {
                    result[pi.Id] = false;
                    continue;
                }

                bool status = await pi.Ingredient.Consume(pi.amount);
                result[pi.Id] = status;
            }

            return result;
        }

        public class ProductIngredient
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public bool ContainsAlcohol { get; set; }
            public int amount { get; set; }
            public Ingredient? Ingredient { get; set; }
        }

    }
}
