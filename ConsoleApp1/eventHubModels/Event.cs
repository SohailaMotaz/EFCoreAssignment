using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConsoleApp1.eventHubModels
{
    public class Event
    {
         public int Id { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int MaxAttendees { get; set; }

        // Navigation properties
        public Event? ParentEvent { get; set; }
        public Organizer Organizer { get; set; }

        // Foreign keys
        public int? ParentEventId { get; set; }
        public int OrganizerId { get; set; }

          // Navigation to children (Subordinates)
    public ICollection<Event> SmallerEvents { get; set; } = new List<Event>();

    }
}