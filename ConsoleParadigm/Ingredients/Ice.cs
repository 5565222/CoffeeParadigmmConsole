namespace ConsoleParadigm;

public class Ice(double netWeight, string iceType = "кубики")
    : Ingredient("Лёд", netWeight)
{
    public string IceType { get; set; } = iceType;

    public override string GetDescription() => $"{Name} ({IceType}, {NetWeight}г)";
}