namespace ConsoleParadigm;

public class Water(double netWeight, double temperature = 20) : Ingredient("Вода", netWeight)
{
    public double Temperature { get; set; } = temperature;

    public override string GetDescription() => $"{Name} ({NetWeight}г, {Temperature}°C)";
}