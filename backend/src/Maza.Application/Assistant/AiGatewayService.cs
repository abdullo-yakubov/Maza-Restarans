using Maza.Application.Assistant.Chat;

namespace Maza.Application.Assistant;

public record AiGatewayResult(string Intent, string? Answer, SuggestResponse? Search);

public class AiGatewayService
{
    private readonly IIntentClassifier _intentClassifier;
    private readonly AssistantService _assistantService;
    private readonly IAiChatService _aiChatService;

    public AiGatewayService(IIntentClassifier intentClassifier, AssistantService assistantService, IAiChatService aiChatService)
    {
        _intentClassifier = intentClassifier;
        _assistantService = assistantService;
        _aiChatService = aiChatService;
    }

    public async Task<AiGatewayResult> HandleAsync(AiChatRequest request, double? lat, double? lng, CancellationToken ct = default)
    {
        var intent = _intentClassifier.Classify(request.Message);

        if (intent == AssistantIntent.Search)
        {
            var search = await _assistantService.SuggestAsync(new SuggestRequest(request.Message, lat, lng, null, null), ct);
            return new AiGatewayResult("search", null, search);
        }

        var answer = await _aiChatService.AnswerAsync(request, ct);
        return new AiGatewayResult("question", answer.Answer, null);
    }
}
