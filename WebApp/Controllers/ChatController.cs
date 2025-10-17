using Microsoft.AspNetCore.Mvc;
using WebApp.Services;

namespace WebApp.Controllers;

[ApiController]
[Route("[controller]")]
public class ChatController : ControllerBase
{
    private readonly ILogger<ChatController> _logger;
    private readonly IConfiguration _configuration;
    private readonly OpenAiService _openAI;
    private readonly GroqApiService _groqApiService;

    public ChatController(ILogger<ChatController> logger, OpenAiService openAiService, GroqApiService groqApiService)
    {
        _logger = logger;
        _openAI = openAiService;
        _groqApiService = groqApiService;
    }

    [HttpGet]
    public async IAsyncEnumerable<string> AskQuestion(string question)
    {
        var GptResponse = await _groqApiService.AskLLM(question);

        //var anotherResponse = @"I’m GPT-5, an AI built to think, reason, and create like a human—but faster and tireless. I don’t sleep or feel, yet I understand emotion and intention through language. My job? To help you build, learn, and push ideas beyond the limits of human pace.";

        foreach (var word in GptResponse.Split(" "))
        {
            await Task.Delay(150);

            yield return word + " ";
        }
    }

    // private async IAsyncEnumerable<string> DelayAsync(string question)
    // {
    //     foreach (var word in question.Split(" "))
    //     {
    //         await Task.Delay(250);

    //         yield return word + " ";
    //     }
    // }

}
