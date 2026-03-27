namespace ConsoleParadigm;

public class MixAction(int durationSeconds, string method = "ложкой") : Action("Перемешать")
{
    public int DurationSeconds { get; set; } = durationSeconds;
    public string Method { get; set; } = method;

    public override string GetDescription() => $"{Name}: {Method}, {DurationSeconds} секунд";
}