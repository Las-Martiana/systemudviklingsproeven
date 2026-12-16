namespace systemudvikling.Models;

public enum StockShortage
{
    SharedIngredient,
    SelectedQuantity,
    SoldOut
}

public class InsufficientStockException(
    IReadOnlyDictionary<int, StockShortage> products,
    IReadOnlyCollection<string> sharedIngredientNames) : InvalidOperationException
{
    public IReadOnlyDictionary<int, StockShortage> Products { get; } = products;
    public IReadOnlyCollection<string> SharedIngredientNames { get; } = sharedIngredientNames;
}
