using System;
using System.ComponentModel.DataAnnotations;

namespace OHAS.Models
{
    public class Patient
    {
        public int PatientId { get; set; }
        public string Address { get; set; } = string.Empty ;
        public int UserId { get; set; }
        public User? User { get; set; }

        [Required] public string FirstName { get; set; } = string.Empty;
        [Required] public string LastName { get; set; } = string.Empty;

        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? Phone { get; set; }
        public string? City { get; set; }
    }
}
