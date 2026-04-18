using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace TaskUserMonitor.Models
{
    public class Todo
    {
        public int Id { get; set; }

        [JsonPropertyName("todo")]
        public string TodoText { get; set; } = string.Empty;
 
        public bool Completed { get; set; }

        public int UserId { get; set; }
    }
}
