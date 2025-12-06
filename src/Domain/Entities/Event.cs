using System;
using System.Data;

namespace Domain.Entities
{
    public class Event
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = "";
        public string Location { get; set; }
        public DateTime StartTime { get; set; } 
        public string Organizer { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}