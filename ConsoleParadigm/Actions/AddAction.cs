namespace ConsoleParadigm;

public class AddAction(Ingredient ingredient) : Action("Добавить")
{
    public Ingredient Ingredient { get; set; } = ingredient;

    public override string GetDescription() => $"{Name}: {Ingredient.GetDescription()}";
}