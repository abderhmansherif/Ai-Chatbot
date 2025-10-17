using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OpenAI.Chat;

namespace WebApp.Services
{
    public class OpenAiService
    {
        private readonly IConfiguration _configuration;
        private readonly ChatClient client;

        public OpenAiService(IConfiguration configuration)
        {
            _configuration = configuration;
            client = new ChatClient(_configuration["OpenAi:ChatModel"], _configuration["OpenAi:Key"]);
        }

        public async Task<string> AskGpt(string question)
        {
            var response = await client.CompleteChatAsync(question);

           return response.Value.ToString();
        }


    }
}