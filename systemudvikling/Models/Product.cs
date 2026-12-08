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
                foreach (ProductIngredient ingredient in Ingredients)
                {
                    if (ingredient.ContainsAlcohol)
                    {
                        return true;
                    }
                }
                return false;
            }
        }

        public class ProductIngredient
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public bool ContainsAlcohol { get; set; }
        }
    }
}
