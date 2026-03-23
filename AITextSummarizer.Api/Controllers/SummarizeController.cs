using AITextSummarizer.Api.Models;
using AITextSummarizer.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AITextSummarizer.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SummarizeController : ControllerBase
{
    private readonly ISummarizerService _summarizerService;
    private readonly ILogger<SummarizeController> _logger;

    public SummarizeController(
        ISummarizerService summarizerService, 
        ILogger<SummarizeController> logger)
    {
        _summarizerService = summarizerService;
        _logger = logger;
    }

    [HttpPost]
    public async Task<ActionResult<SummarizeResponse>> Summarize([FromBody] SummarizeRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Text))
        {
            _logger.LogWarning("Summarize called with empty text.");
            return BadRequest("Text to summarize cannot be empty.");
        }

        try
        {
            _logger.LogInformation("Summarization started for text length: {Length}", request.Text.Length);
            var result = await _summarizerService.SummarizeTextAsync(request);
            _logger.LogInformation("Summarization completed successfully.");
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during summarization.");
            return StatusCode(500, "An error occurred while processing your request.");
        }
    }
}
