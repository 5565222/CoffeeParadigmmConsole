namespace ConsoleParadigm;

public class BoilAction(int durationSeconds, double targetTemperature = 100) : Action("Вскипятить")
{
    public int DurationSeconds { get; set; } = durationSeconds;
    public double TargetTemperature { get; set; } = targetTemperature;

    public override string GetDescription() => $"{Name}: до {TargetTemperature}°C, {DurationSeconds} секунд";
}