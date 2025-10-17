using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApp.Models
{
    public class MessagesHistory
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Role { get; set; }
        public string Content { get; set; }
    }
}