namespace ConsoleParadigm;

public class DrinkCrudService
{
    private readonly List<Drink> _drinks = [];
    private readonly List<Ingredient> _ingredients = [];

    public DrinkCrudService()
    {
        InitializeIngredients();
    }

    private void InitializeIngredients()
    {
        _ingredients.AddRange([
            new Water(250, 20),
            new Coffee("Арабика", 18, "средняя", "средний"),
            new Coffee("Робуста", 18, "темная", "крупный"),
            new Syrup("Ванильный", 30),
            new Syrup("Карамельный", 30),
            new Syrup("Шоколадный", 30),
            new Syrup("Лесной орех", 30),
            new Milk(200, 3.2, false),
            new Milk(150, 1.5, false),
            new Ice(100, "кубики"),
            new Ice(80, "дробленый")
        ]);
    }

    public Drink CreateDrink(string name)
    {
        var drink = new Drink(name);
        _drinks.Add(drink);
        Console.WriteLine($"Напиток \"{name}\"успешно создан (ID: {drink.Id})");
        return drink;
    }

    public List<Drink> GetAllDrinks() => _drinks.ToList();

    public Drink? GetDrinkById(int id) => _drinks.FirstOrDefault(d => d.Id == id);

    public List<Ingredient> GetAllIngredients() => _ingredients.ToList();

    public Ingredient? GetIngredientById(int id) => _ingredients.FirstOrDefault(i => i.Id == id);

    public List<T> GetIngredientsByType<T>() where T : Ingredient =>
        _ingredients.OfType<T>().ToList();

    public bool UpdateDrinkName(int id, string newName)
    {
        var drink = GetDrinkById(id);
        if (drink == null)
        {
            Console.WriteLine($"Напиток с ID {id} не найден");
            return false;
        }

        drink.Name = newName;
        Console.WriteLine($"Напиток обновлен. Новое название: {newName}");
        return true;
    }

    public bool AddIngredientToDrink(int drinkId, int ingredientId, double quantity)
    {
        var drink = GetDrinkById(drinkId);
        if (drink == null)
        {
            Console.WriteLine($"Напиток с ID {drinkId} не найден");
            return false;
        }

        var ingredient = GetIngredientById(ingredientId);
        if (ingredient == null)
        {
            Console.WriteLine($"Ингредиент с ID {ingredientId} не найден");
            return false;
        }

        drink.AddIngredient(ingredient, quantity);
        Console.WriteLine($"Ингредиент \"{ingredient.Name}\"добавлен к напитку \"{drink.Name}\"");
        return true;
    }

    public bool AddActionToDrink(int drinkId, Action action, int stepOrder)
    {
        var drink = GetDrinkById(drinkId);
        if (drink == null)
        {
            Console.WriteLine($"Напиток с ID {drinkId} не найден");
            return false;
        }

        drink.AddAction(action, stepOrder);
        Console.WriteLine($"Добавлено действие: {action.GetDescription()}");
        return true;
    }

    public bool DeleteDrink(int id)
    {
        var drink = GetDrinkById(id);
        if (drink == null)
        {
            Console.WriteLine($"Напиток с ID {id} не найден");
            return false;
        }

        _drinks.Remove(drink);
        Console.WriteLine($"Напиток \"{drink.Name}\"(ID: {id}) удален");
        return true;
    }

    public bool RemoveIngredientFromDrink(int drinkId, int ingredientId)
    {
        var drink = GetDrinkById(drinkId);
        if (drink == null)
        {
            Console.WriteLine($"Напиток с ID {drinkId} не найден");
            return false;
        }

        var ingredient = GetIngredientById(ingredientId);
        if (ingredient == null)
        {
            Console.WriteLine($"Ингредиент с ID {ingredientId} не найден");
            return false;
        }

        drink.RemoveIngredient(ingredient);
        Console.WriteLine($"Ингредиент \"{ingredient.Name}\"удален из напитка \"{drink.Name}\"");
        return true;
    }

    public void DisplayAllDrinks()
    {
        Console.WriteLine("СПИСОК ВСЕХ НАПИТКОВ:");
        Console.WriteLine(new string('-', 50));

        if (_drinks.Count == 0)
        {
            Console.WriteLine("Нет созданных напитков");
        }
        else
        {
            foreach (var drink in _drinks)
            {
                Console.WriteLine($"[ID: {drink.Id}] {drink.Name}");
                Console.WriteLine($"Ингредиентов: {drink.DrinkIngredients.Count}, Действий: {drink.DrinkActions.Count}");
            }
        }
        Console.WriteLine(new string('-', 50));
        Console.WriteLine();
    }

    public void DisplayAllIngredients()
    {
        Console.WriteLine("ДОСТУПНЫЕ ИНГРЕДИЕНТЫ:");
        Console.WriteLine(new string('-', 50));

        var water = _ingredients.OfType<Water>().ToList();
        var coffee = _ingredients.OfType<Coffee>().ToList();
        var syrups = _ingredients.OfType<Syrup>().ToList();
        var milk = _ingredients.OfType<Milk>().ToList();
        var ice = _ingredients.OfType<Ice>().ToList();

        if (water.Count != 0)
        {
            Console.WriteLine("ВОДА:");
            foreach (var w in water) Console.WriteLine($"[ID: {w.Id}] {w.GetDescription()}");
        }
        if (coffee.Count != 0)
        {
            Console.WriteLine("КОФЕ:");
            foreach (var c in coffee) Console.WriteLine($"[ID: {c.Id}] {c.GetDescription()}");
        }
        if (syrups.Count != 0)
        {
            Console.WriteLine("СИРОПЫ:");
            foreach (var s in syrups) Console.WriteLine($"[ID: {s.Id}] {s.GetDescription()}");
        }
        if (milk.Count != 0)
        {
            Console.WriteLine("МОЛОКО:");
            foreach (var m in milk) Console.WriteLine($"[ID: {m.Id}] {m.GetDescription()}");
        }
        if (ice.Count != 0)
        {
            Console.WriteLine("ЛЁД:");
            foreach (var i in ice) Console.WriteLine($"[ID: {i.Id}] {i.GetDescription()}");
        }

        Console.WriteLine(new string('-', 50));
        Console.WriteLine();
    }

    public void DisplayDrinkRecipe(int id)
    {
        var drink = GetDrinkById(id);
        if (drink == null)
        {
            Console.WriteLine($"Напиток с ID {id} не найден");
            return;
        }
        drink.DisplayRecipe();
    }
}