namespace ConsoleParadigm;

public class Coffee(string name, double netWeight, string roastLevel, string grindSize)
    : Ingredient(name, netWeight)
{
    public string RoastLevel { get; set; } = roastLevel;
    public string GrindSize { get; set; } = grindSize;

    public override string GetDescription() => $"{Name} ({RoastLevel} обжарка, помол: {GrindSize}, {NetWeight}г)";
}