namespace ConsoleParadigm;

public class DrinkAction(Drink drink, Action action, int stepOrder)
{
    public int Id { get; private set; } = _nextId++;
    public Drink Drink { get; set; } = drink;
    public Action Action { get; set; } = action;
    public int StepOrder { get; set; } = stepOrder;

    private static int _nextId = 1;
}