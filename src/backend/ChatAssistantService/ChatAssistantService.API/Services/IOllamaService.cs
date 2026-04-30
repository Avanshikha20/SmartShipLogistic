namespace ChatAssistantService.API.Services;

public interface IOllamaService
{
    Task<string> GenerateResponseAsync(string prompt, CancellationToken cancellationToken);
}
