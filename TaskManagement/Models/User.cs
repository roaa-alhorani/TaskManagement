using System.ComponentModel.DataAnnotations;

namespace TaskManagement.Models
{
    public class User
    {
        public long Id { get; set; }
        [MaxLength(100)]
        public string Username { get; set; } // Unique
        [MaxLength(200)]
        public string Email { get; set; } // Unique
        public string HashedPassword { get; set; }
    }
}
