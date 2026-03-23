using OpenAI.Chat;
using AITextSummarizer.Api.Models;
using Polly;
using Polly.Retry;

namespace AITextSummarizer.Api.Services;

public class OpenAISummarizerService : ISummarizerService
{
    private readonly ChatClient _chatClient;
    private readonly ILogger<OpenAISummarizerService> _logger;
    private readonly AsyncRetryPolicy _retryPolicy;

    public OpenAISummarizerService(
        ChatClient chatClient,
        ILogger<OpenAISummarizerService> logger)
    {
        _chatClient = chatClient;
        _logger = logger;

        // Implementation of retry + logging as requested
        _retryPolicy = Policy
            .Handle<Exception>() // Specific exceptions like HttpRequestException could be handled here
            .WaitAndRetryAsync(3, retryAttempt =>
                TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                (exception, timeSpan, retryCount, context) =>
                {
                    _logger.LogWarning("Retry {RetryCount} due to: {Message}. Waiting {WaitTime} before next attempt.",
                        retryCount, exception.Message, timeSpan);
                });
    }

    public async Task<SummarizeResponse> SummarizeTextAsync(SummarizeRequest request)
    {
        return await _retryPolicy.ExecuteAsync(async () =>
        {
            _logger.LogInformation("Requesting summary from OpenAI for input: {InputLength} chars", request.Text.Length);

            try
            {
                ChatCompletion completion = await _chatClient.CompleteChatAsync(new ChatMessage[]
                {
                    new SystemChatMessage("You are a helpful assistant that summarizes text concisely."),
                    new UserChatMessage($"Please summarize the following text:\n\n{request.Text}")
                });

                string summary = completion.Content[0].Text;
                _logger.LogInformation("Summary received successfully.");

                return new SummarizeResponse { Summary = summary };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while calling OpenAI API.");
                throw; // Rethrow to trigger Polly retry
            }
        });
    }
}
