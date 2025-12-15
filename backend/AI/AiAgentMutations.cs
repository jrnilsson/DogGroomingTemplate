using backend.AI;
using backend.Schema.Mutations;

namespace backend.AI;

[ExtendObjectType(typeof(Mutation))]
public class AiAgentMutations
{
    /// <summary>
    /// Processes a chat message through the AI agent and returns the response.
    /// </summary>
    /// <param name="aiAgentService">The AI agent service for processing messages</param>
    /// <param name="httpContextAccessor">HTTP context accessor for session management</param>
    /// <param name="logger">Logger for error tracking</param>
    /// <param name="input">The chat message input containing message and conversation history</param>
    /// <param name="cancellationToken">Cancellation token for request cancellation</param>
    /// <returns>Chat response containing the AI's reply or error information</returns>
    public async Task<ChatResponse> SendChatMessage(
        [Service] IAiAgentService aiAgentService,
        [Service] IHttpContextAccessor httpContextAccessor,
        [Service] ILogger<AiAgentMutations> logger,
        ChatMessageInput input,
        CancellationToken cancellationToken = default)
    {
        if (input == null || string.IsNullOrWhiteSpace(input.Message))
        {
            return new ChatResponse
            {
                Message = "",
                Success = false,
                Error = "Message is required."
            };
        }

        try
        {
            var userId = httpContextAccessor.HttpContext?.Session?.Id ?? "anonymous";

            var history = input.ConversationHistory?
                .Select(m => new ConversationMessage { Role = m.Role ?? "user", Content = m.Content ?? "" })
                .ToList() ?? new List<ConversationMessage>();

            var response = await aiAgentService.ProcessMessageAsync(userId, input.Message, history);

            return new ChatResponse
            {
                Message = response ?? "",
                Success = true,
                Error = null
            };
        }
        catch (OperationCanceledException)
        {
            logger.LogInformation("SendChatMessage cancelled by client.");
            return new ChatResponse { Message = "", Success = false, Error = "Request cancelled." };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error processing chat message: {ErrorMessage}", ex.Message);
            return new ChatResponse { Message = "", Success = false, Error = "I'm sorry, I encountered an error processing your message. Please try again." };
        }
    }
}