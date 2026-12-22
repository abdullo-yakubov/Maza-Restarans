using FluentValidation;

namespace Maza.Api.Contracts.Ai;

public class ChatMessageValidator : AbstractValidator<ChatMessage>
{
    public ChatMessageValidator()
    {
        RuleFor(x => x.Role).Must(r => r is "user" or "assistant")
            .WithMessage("Role must be either 'user' or 'assistant'.");
        RuleFor(x => x.Content).NotEmpty().MaximumLength(4000);
    }
}

public class ChatRequestValidator : AbstractValidator<ChatRequest>
{
    public ChatRequestValidator()
    {
        RuleFor(x => x.Message).NotEmpty().MaximumLength(2000);
        RuleForEach(x => x.History).SetValidator(new ChatMessageValidator());
    }
}
