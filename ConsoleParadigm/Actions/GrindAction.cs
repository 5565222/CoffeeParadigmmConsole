namespace ConsoleParadigm;

public class GrindAction(string grindSize, int durationSeconds) : Action("Перемолоть")
{
    public string GrindSize { get; set; } = grindSize;
    public int DurationSeconds { get; set; } = durationSeconds;

    public override string GetDescription() => $"{Name}: до {GrindSize} помола, {DurationSeconds} секунд";
}