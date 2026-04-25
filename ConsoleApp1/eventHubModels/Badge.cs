using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.eventHubModels
{
    public class Badge
    {
        public Guid Id { get; set; }
        public string Tier { get; set; }
        public DateTime DateIssued { get; set; }
        
        //Navigation properties
        public Attendee Attendee { get; set; }
        //Foreign keys
        public int AttendeeId { get; set; }


    }
}