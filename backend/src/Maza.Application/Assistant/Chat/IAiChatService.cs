namespace Maza.Application.Assistant.Chat;

public interface IAiChatService
{
    Task<AiChatAnswer> AnswerAsync(AiChatRequest request, CancellationToken ct = default);
}
