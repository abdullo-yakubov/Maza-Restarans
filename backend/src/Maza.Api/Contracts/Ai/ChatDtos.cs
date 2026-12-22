namespace Maza.Api.Contracts.Ai;

public class ChatMessage
{
    public string Role { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}

public class ChatRequest
{
    public string Message { get; set; } = string.Empty;
    public List<ChatMessage>? History { get; set; }
    public double? Lat { get; set; }
    public double? Lng { get; set; }
}
