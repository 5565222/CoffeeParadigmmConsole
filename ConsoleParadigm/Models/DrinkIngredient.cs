namespace ConsoleParadigm;

public class DrinkIngredient(Drink drink, Ingredient ingredient, double quantity)
{
    public int Id { get; private set; } = _nextId++;
    public Drink Drink { get; set; } = drink;
    public Ingredient Ingredient { get; set; } = ingredient;
    public double Quantity { get; set; } = quantity;

    private static int _nextId = 1;
}