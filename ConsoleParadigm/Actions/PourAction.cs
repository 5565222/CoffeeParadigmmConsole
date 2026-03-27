namespace ConsoleParadigm;

public class PourAction(int durationSeconds, string waterAmount) : Action("Пролить")
{
    public int DurationSeconds { get; set; } = durationSeconds;
    public string WaterAmount { get; set; } = waterAmount;

    public override string GetDescription() => $"{Name}: {WaterAmount} воды, {DurationSeconds} секунд";
}