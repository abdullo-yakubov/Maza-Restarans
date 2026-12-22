namespace Maza.Application.Assistant.Chat;

public record ChatTurn(string Role, string Content);

public record AiChatRequest(string Message, IReadOnlyList<ChatTurn> History);

public record AiChatAnswer(string Answer, bool UsedLlm);
