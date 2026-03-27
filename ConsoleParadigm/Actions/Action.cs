namespace ConsoleParadigm;

public abstract class Action(string name) : IElement
{
    public int Id { get; private set; } = _nextId++;
    public string Name { get; protected set; } = name;
    public int StepNumber { get; set; }

    private static int _nextId = 1;

    public abstract string GetDescription();
}