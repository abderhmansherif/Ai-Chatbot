using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Models;

namespace WebApp.Services
{
    public class GroqApiService
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;
        private readonly List<MessagesHistory> messagesHistory;
        private readonly AppDbContext _context;

        public GroqApiService(IConfiguration configuration, AppDbContext appDbContext)
        {
            _configuration = configuration;

            _context = appDbContext;

            _httpClient = new HttpClient()
            {
                BaseAddress = new Uri(_configuration["Groq:BaseAddress"])
            };

            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {_configuration["Groq:Key"]}");

            messagesHistory = new List<MessagesHistory>();
        }

        public async Task<string> AskLLM(string question)
        {
            var MessagesHistory = _context.MessagesHistories.AsNoTracking()
                                      .OrderByDescending(x => x.CreatedAt)
                                      .Take(10)
                                      .OrderBy(x => x.CreatedAt)
                                      .Select(x => new { role = x.Role, content = x.Content })
                                      .ToList();


            MessagesHistory.Insert(0, new
            {
                role = "system",
                content = "You are conding assistant..."
             });
            MessagesHistory.Add(new { role = "user", content = question });

            _context.MessagesHistories.Add(new Models.MessagesHistory { Role = "user", Content = question , CreatedAt = DateTime.UtcNow });

            var payload = new
            {
                model = _configuration["Groq:model"],

                messages = MessagesHistory
            };

            var response = await _httpClient.PostAsJsonAsync("chat/completions", payload);

            var json = await response.Content.ReadAsStringAsync();

          
           using var doc = JsonDocument.Parse(json);
            

           var choices = doc.RootElement.GetProperty("choices");
            if (choices.GetArrayLength() == 0)
               return "No Response";


            var answer = choices[0].GetProperty("message").GetProperty("content").GetString();

            messagesHistory.Add(new MessagesHistory() {Role = "assistant", Content = answer ?? "No Response"});


            _context.MessagesHistories.Add(new Models.MessagesHistory { Role = "assistant", Content = answer ?? "No Response", CreatedAt = DateTime.UtcNow });
            await _context.SaveChangesAsync();

            return answer ?? "No Response";
        }
    }
}