using System.ComponentModel.DataAnnotations;

namespace EF_Core_Assignment_2.Models
{
    public class Attendee
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public Address Address { get; set; }

        public Badge? Badge { get; set; }

        public List<Registration> Registrations { get; set; } = new();
    }
}
