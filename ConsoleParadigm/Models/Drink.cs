namespace ConsoleParadigm;

public class Drink(string name)
{
    private static int _nextId = 1;
    private readonly List<DrinkAction> _drinkActions = [];
    private readonly List<DrinkIngredient> _drinkIngredients = [];

    public int Id { get; private set; } = _nextId++;
    public string Name { get; set; } = name;
    public DateTime CreatedAt { get; private set; } = DateTime.Now;
    public DateTime UpdatedAt { get; private set; } = DateTime.Now;

    public IReadOnlyList<DrinkAction> DrinkActions => _drinkActions.AsReadOnly();
    public IReadOnlyList<DrinkIngredient> DrinkIngredients => _drinkIngredients.AsReadOnly();

    public IEnumerable<Action> Actions => _drinkActions
        .OrderBy(da => da.StepOrder)
        .Select(da => da.Action);

    public IEnumerable<Ingredient> Ingredients => _drinkIngredients
        .Select(di => di.Ingredient);

    public void AddAction(Action action, int stepOrder)
    {
        action.StepNumber = stepOrder;
        var drinkAction = new DrinkAction(this, action, stepOrder);
        _drinkActions.Add(drinkAction);
        UpdatedAt = DateTime.Now;
    }

    public void AddIngredient(Ingredient ingredient, double quantity)
    {
        var drinkIngredient = new DrinkIngredient(this, ingredient, quantity);
        _drinkIngredients.Add(drinkIngredient);
        UpdatedAt = DateTime.Now;
    }

    public void RemoveAction(Action action)
    {
        var drinkAction = _drinkActions.FirstOrDefault(da => da.Action == action);
        if (drinkAction != null)
        {
            _drinkActions.Remove(drinkAction);
            UpdatedAt = DateTime.Now;
        }
    }

    public void RemoveIngredient(Ingredient ingredient)
    {
        var drinkIngredient = _drinkIngredients.FirstOrDefault(di => di.Ingredient == ingredient);
        if (drinkIngredient != null)
        {
            _drinkIngredients.Remove(drinkIngredient);
            UpdatedAt = DateTime.Now;
        }
    }

    public string GetDescription() => $"{Name} (ID: {Id})";

    public void DisplayRecipe()
    {
        Console.WriteLine($"РЕЦЕПТ НАПИТКА: {Name} (ID: {Id})");
        Console.WriteLine($"Создан: {CreatedAt:dd.MM.yyyy HH:mm}, Обновлен: {UpdatedAt:dd.MM.yyyy HH:mm}");

        Console.WriteLine();

        Console.WriteLine(new string('-', 50));

        Console.WriteLine("ИНГРЕДИЕНТЫ:");

        Console.WriteLine(new string('-', 50));
        
        if (_drinkIngredients.Count != 0)
        {
            foreach (var di in _drinkIngredients.OrderBy(di => di.Ingredient.Name))
            {
                Console.WriteLine($"{di.Ingredient.GetDescription()}");
                Console.WriteLine($"Количество в рецепте: {di.Quantity}г");
            }
        }
        else
        {
            Console.WriteLine("(Нет добавленных ингредиентов)");
        }

        Console.WriteLine();

        Console.WriteLine(new string('-', 50));

        Console.WriteLine("ПОСЛЕДОВАТЕЛЬНОСТЬ ДЕЙСТВИЙ:");
        
        Console.WriteLine(new string('-', 50));

        var orderedActions = _drinkActions.OrderBy(da => da.StepOrder).ToList();
        if (orderedActions.Count != 0)
        {
            foreach (var da in orderedActions)
            {
                Console.WriteLine($"{da.StepOrder}. {da.Action.GetDescription()}");
            }
        }
        else
        {
            Console.WriteLine("(Нет добавленных действий)");
        }
                
        Console.WriteLine();
    }
}