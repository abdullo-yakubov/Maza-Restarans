namespace Maza.Application.Assistant.Chat;

public class IntentClassifier : IIntentClassifier
{
    private static readonly string[] QuestionMarkers =
    {
        "как", "почему", "что", "где", "можно ли",
        "what", "why", "how", "where", "is it possible",
    };

    public AssistantIntent Classify(string message)
    {
        if (string.IsNullOrWhiteSpace(message)) return AssistantIntent.Search;

        var normalized = message.ToLowerInvariant();
        return QuestionMarkers.Any(normalized.Contains)
            ? AssistantIntent.Question
            : AssistantIntent.Search;
    }
}
