using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using backend.AI;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace backend.AI
{
  public class GeminiAiAgentService : IAiAgentService
  {
    private readonly HttpClient _httpClient;
    private readonly GeminiSettings _settings;
    private readonly IEnumerable<IFunctionHandler> _functionHandlers;
    private readonly ILogger<GeminiAiAgentService> _logger;

    public GeminiAiAgentService(
        HttpClient httpClient,
        IOptions<GeminiSettings> settings,
        IEnumerable<IFunctionHandler> functionHandlers,
        ILogger<GeminiAiAgentService> logger)
    {
      _httpClient = httpClient;
      _settings = settings.Value;
      _functionHandlers = functionHandlers;
      _logger = logger;
    }

    /// <summary>
    /// Processes a user message through the AI agent, handling function calls and conversation flow.
    /// </summary>
    /// <param name="userId">Unique identifier for the user session</param>
    /// <param name="message">The user's message to process</param>
    /// <param name="conversationHistory">Previous conversation messages for context</param>
    /// <returns>AI assistant's response message</returns>
    public async Task<string> ProcessMessageAsync(string userId, string message, List<ConversationMessage> conversationHistory)
    {
      _logger.LogDebug("Processing message for user {UserId} with {HistoryCount} conversation history items", userId, conversationHistory.Count);

      try
      {
        var request = new GeminiRequest
        {
          Contents = ConvertHistoryToGeminiFormat(message, conversationHistory),
          Tools = BuildToolsFromHandlers(),
          SystemInstruction = new GeminiSystemInstruction
          {
            Parts = new List<GeminiPart>
                {
                    new GeminiPart { Text = _settings.SystemPrompt }
                }
          }
        };

        for (int iteration = 0; iteration < _settings.MaxIterations; iteration++)
        {
          _logger.LogDebug("AI conversation iteration {Iteration} for user {UserId}", iteration + 1, userId);
          var response = await CallGeminiAsync(request);

          if (response?.Candidates?.Any() == true)
          {
            var candidate = response.Candidates.First();

            if (candidate.Content?.Parts?.Any() == true)
            {
              var functionCalls = candidate.Content.Parts
                  .Where(p => p.FunctionCall != null)
                  .ToList();

              if (functionCalls.Any())
              {
                // AI wants to call functions
                var functionResponseParts = new List<GeminiPart>();

                foreach (var part in functionCalls)
                {
                  _logger.LogDebug("Executing function {FunctionName} for user {UserId}", part.FunctionCall?.Name, userId);
                  
                  var result = await ExecuteFunctionAsync(
                      userId,
                      part.FunctionCall!.Name,
                      part.FunctionCall.Args);

                  _logger.LogDebug("Function {FunctionName} executed successfully for user {UserId}", part.FunctionCall.Name, userId);

                  functionResponseParts.Add(new GeminiPart
                  {
                    FunctionResponse = new GeminiFunctionResponse
                    {
                      Name = part.FunctionCall.Name,
                      Response = new Dictionary<string, object>
                      {
                        ["result"] = result
                      }
                    }
                  });
                }

                // Add function call and response to conversation
                request.Contents.Add(new GeminiContent
                {
                  Role = "model",
                  Parts = functionCalls
                });

                request.Contents.Add(new GeminiContent
                {
                  Role = "user",
                  Parts = functionResponseParts
                });

                // Continue the loop to get AI's final response
                continue;
              }
              else
              {
                // AI returned a text response
                var textPart = candidate.Content.Parts.FirstOrDefault(p => !string.IsNullOrEmpty(p.Text));
                if (textPart != null)
                {
                  return textPart.Text ?? "I'm sorry, I couldn't generate a response.";
                }
              }
            }
          }

          break; // Exit if no valid response
        }

        return "I'm sorry, I couldn't generate a response.";
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Error processing message for user {UserId}: {ErrorMessage}", userId, ex.Message);
        throw new Exception($"Error processing message: {ex.Message}", ex);
      }
    }
    private List<GeminiContent> ConvertHistoryToGeminiFormat(string message, List<ConversationMessage> conversationHistory)
    {
      var contents = new List<GeminiContent>();

      // Add conversation history (only text parts)
      foreach (var msg in conversationHistory)
      {
        contents.Add(new GeminiContent
        {
          Role = msg.Role == "assistant" ? "model" : "user",
          Parts = new List<GeminiPart>
            {
                new GeminiPart { Text = msg.Content }
            }
        });
      }

      // Add current message (only text)
      contents.Add(new GeminiContent
      {
        Role = "user",
        Parts = new List<GeminiPart>
        {
            new GeminiPart { Text = message }
        }
      });

      return contents;
    }

    private async Task<GeminiResponse> CallGeminiAsync(GeminiRequest request)
    {
      _logger.LogDebug("Calling Gemini API with {PartCount} content parts", request.Contents.Sum(c => c.Parts.Count));

      var jsonOptions = new JsonSerializerOptions
      {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
      };

      var json = JsonSerializer.Serialize(request, jsonOptions);

      var url = $"https://generativelanguage.googleapis.com/v1beta/models/{_settings.Model}:generateContent?key={_settings.ApiKey}";

      var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
      var response = await _httpClient.PostAsync(url, content);

      if (!response.IsSuccessStatusCode)
      {
        var error = await response.Content.ReadAsStringAsync();
        _logger.LogError("Gemini API error: Status={StatusCode}, Error={Error}", response.StatusCode, error);
        throw new Exception($"Gemini API error: {error}");
      }

      var responseJson = await response.Content.ReadAsStringAsync();
      _logger.LogDebug("Gemini API response received successfully");
      
      return JsonSerializer.Deserialize<GeminiResponse>(responseJson, jsonOptions)
          ?? throw new Exception("Failed to deserialize Gemini response");
    }

    private List<GeminiTool> BuildToolsFromHandlers()
    {
      var declarations = new List<GeminiFunctionDeclaration>();

      foreach (var handler in _functionHandlers)
      {
        switch (handler.FunctionName)
        {
          case "get_services":
            declarations.Add(new GeminiFunctionDeclaration
            {
              Name = "get_services",
              Description = "Gets available grooming services and their details including prices and duration",
              Parameters = new GeminiParameters
              {
                Type = "object",
                Properties = new Dictionary<string, GeminiProperty>(),
                Required = new List<string>()
              }
            });
            break;
        }
      }

      return new List<GeminiTool>
    {
        new GeminiTool { FunctionDeclarations = declarations }
    };
    }

    private async Task<string> ExecuteFunctionAsync(
        string userId,
        string functionName,
        Dictionary<string, object> args)
    {
      var handler = _functionHandlers.FirstOrDefault(h => h.FunctionName == functionName);

      if (handler == null)
      {
        return $"Unknown function: {functionName}";
      }

      return await handler.ExecuteAsync(userId, args ?? new Dictionary<string, object>());
    }
  }
}