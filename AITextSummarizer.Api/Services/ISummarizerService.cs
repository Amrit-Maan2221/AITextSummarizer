using AITextSummarizer.Api.Models;

namespace AITextSummarizer.Api.Services;

public interface ISummarizerService
{
    Task<SummarizeResponse> SummarizeTextAsync(SummarizeRequest request);
}
