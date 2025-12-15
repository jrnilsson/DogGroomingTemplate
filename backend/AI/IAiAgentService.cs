namespace backend.AI
{
  public interface IAiAgentService
  {
    Task<string> ProcessMessageAsync(string userId, string message, List<ConversationMessage> conversationHistory);
  }
  public class ConversationMessage
  {
    public string Role { get; set; } = "user";
    public string Content { get; set; } = "";
  }
}
