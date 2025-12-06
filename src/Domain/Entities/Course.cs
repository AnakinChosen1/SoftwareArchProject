using System;
namespace Domain.Entities
{
    public class Course
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = "";
        public string CourseCode { get; set; } = "";
        public string Description { get; set; } = "";
        public int Credits { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}