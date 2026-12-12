namespace BrainRush.Models;

public sealed class Question
{
    public string Mode { get; init; } = "";
    public string Text { get; init; } = "";
    public string[] Choices { get; init; } = [];
    public string Answer { get; init; } = "";
    public string Explanation { get; init; } = "";
}