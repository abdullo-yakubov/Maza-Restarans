namespace Maza.Application.Assistant.Chat;

public enum AssistantIntent
{
    Search,
    Question,
}

public interface IIntentClassifier
{
    AssistantIntent Classify(string message);
}
