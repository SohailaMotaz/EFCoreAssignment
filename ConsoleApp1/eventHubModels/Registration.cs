using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.eventHubModels
{
    public class Registration
    {
        public Attendee Attendee { get; set; }
        public Event Event { get; set; }
        public int AttendeeId { get; set; }
        public int EventId { get; set; }
        public DateTime AddedAt { get; set; }
        public DateTime LastModifiedAt { get; set; }
        public string? ShortNote {get;set;}

    }
}