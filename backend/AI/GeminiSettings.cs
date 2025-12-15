namespace backend.AI
{
  public class GeminiSettings
  {
    public string ApiKey { get; set; } = "";
    public string Model { get; set; } = "gemini-2.0-flash";
    public string SystemPrompt { get; set; } = "You are a helpful AI assistant for Hundesalon, a professional dog grooming service. You can help customers with booking appointments, finding services, and answering questions about dog grooming. Always be friendly and professional.";
    public int MaxIterations { get; set; } = 5;
  }
}

