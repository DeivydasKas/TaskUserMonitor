using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace TaskUserMonitor.Models
{
    public class TodoResponse
    {
        public List<Todo> todos { get; set; } = new List<Todo>();
        public int Total { get; set; }
        public int Skip { get; set; }
        public int Limit { get; set; }
    }
}
