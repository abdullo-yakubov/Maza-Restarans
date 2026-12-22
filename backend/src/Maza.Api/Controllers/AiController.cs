using System.Security.Claims;
using FluentValidation;
using Maza.Api.Contracts.Ai;
using Maza.Api.Infrastructure;
using Maza.Application.Assistant;
using Maza.Application.Assistant.Chat;
using Maza.Application.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Maza.Api.Controllers;

[ApiController]
[Route("api/v1/ai")]
public class AiController : ControllerBase
{
    private readonly AiGatewayService _gateway;
    private readonly IValidator<ChatRequest> _chatRequestValidator;
    private readonly IAnalyticsTracker _analyticsTracker;

    public AiController(AiGatewayService gateway, IValidator<ChatRequest> chatRequestValidator, IAnalyticsTracker analyticsTracker)
    {
        _gateway = gateway;
        _chatRequestValidator = chatRequestValidator;
        _analyticsTracker = analyticsTracker;
    }

    private Guid? CurrentUserIdOrNull
    {
        get
        {
            var sub = User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            return sub is not null && Guid.TryParse(sub, out var parsed) ? parsed : null;
        }
    }

    [HttpPost("chat")]
    public async Task<IActionResult> Chat([FromBody] ChatRequest dto, CancellationToken ct)
    {
        await _chatRequestValidator.ValidateAndThrowAsync(dto, ct);

        var history = (dto.History ?? new List<ChatMessage>())
            .Select(m => new ChatTurn(m.Role, m.Content))
            .ToList();

        var result = await _gateway.HandleAsync(new AiChatRequest(dto.Message, history), dto.Lat, dto.Lng, ct);

        _analyticsTracker.Track(AnalyticsEventTypes.Assistant, HttpContext.GetAnalyticsSessionId(), CurrentUserIdOrNull, null,
            $"{{\"mode\":\"ai_chat\",\"intent\":\"{result.Intent}\"}}");

        return Ok(result);
    }
}
