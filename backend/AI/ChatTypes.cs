namespace backend.AI
{
  public class ChatMessageInput
  {
    public string Message { get; set; } = "";
    public List<ConversationMessageInput>? ConversationHistory { get; set; }
  }

  public class ConversationMessageInput
  {
    public string Role { get; set; } = "user";
    public string Content { get; set; } = "";
  }

  public class ChatResponse
  {
    public string Message { get; set; } = "";
    public bool Success { get; set; }
    public string? Error { get; set; }
  }
}