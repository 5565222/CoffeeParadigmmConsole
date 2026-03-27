namespace ConsoleParadigm;

public class Milk(double netWeight, double fatPercentage, bool isFrothed = false)
    : Ingredient("Молоко", netWeight)
{
    public double FatPercentage { get; set; } = fatPercentage;
    public bool IsFrothed { get; set; } = isFrothed;

    public override string GetDescription()
    {
        string frothedText = IsFrothed ? " (взбитое)" : "";
        return $"{Name} (жирность {FatPercentage}%, {NetWeight}г){frothedText}";
    }
}