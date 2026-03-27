namespace ConsoleParadigm;

public class WhipAction(int durationSeconds, string intensity = "средняя") : Action("Взбить")
{
    public int DurationSeconds { get; set; } = durationSeconds;
    public string Intensity { get; set; } = intensity;

    public override string GetDescription() => $"{Name}: интенсивность {Intensity}, {DurationSeconds} секунд";
}