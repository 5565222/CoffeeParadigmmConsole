namespace ConsoleParadigm;

public abstract class Ingredient(string name, double netWeight) : IElement
{
    public int Id { get; private set; } = _nextId++;
    public string Name { get; protected set; } = name;
    public double NetWeight { get; protected set; } = netWeight;

    private static int _nextId = 1;

    public virtual string GetDescription() => $"{Name} ({NetWeight}г)";
}