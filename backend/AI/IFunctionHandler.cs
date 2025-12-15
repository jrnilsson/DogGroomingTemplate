namespace backend.AI
{
  public interface IFunctionHandler
  {
    string FunctionName { get; }
    Task<string> ExecuteAsync(string userId, Dictionary<string, object> args);
  }
}