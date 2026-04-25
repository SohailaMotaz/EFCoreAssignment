using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.eventHubModels
{
    public class Organizer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Company { get; set; }
        public string? Status { get; set; }
        public string Biography { get; set; }
        public string Website { get; set; }
        public string logo { get; set; }

        // Navigation properties
        public ICollection<Event> Events { get; set; } = new List<Event>();
    }
}