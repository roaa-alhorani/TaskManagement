using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskManagement.Models
{
    public class Task
    {
        public long Id { get; set; }
        [MaxLength(200)]
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        [ForeignKey("Status")]
        public long StatusId { get; set; }
        public Lookup? Status { get; set; } // Navigation Property

        [ForeignKey("User")]
        public long UserId { get; set; }
        public User? User { get; set; } // Navigation Property
    }
}
