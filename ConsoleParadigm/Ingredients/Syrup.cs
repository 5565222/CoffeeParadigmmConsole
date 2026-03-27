namespace ConsoleParadigm;

public class Syrup(string flavor, double netWeight)
    : Ingredient($"{flavor} сироп", netWeight)
{
    public string Flavor { get; set; } = flavor;

    public override string GetDescription() => $"{Name} ({Flavor}, {NetWeight}г)";
}