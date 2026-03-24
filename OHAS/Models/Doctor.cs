using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OHAS.Models
{
    public class Doctor
    {
        public int DoctorId { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }
        [Required] public string FirstName { get; set; } = string.Empty;
        [Required] public string LastName { get; set; } = string.Empty;

        public string? Location { get; set; }
        public decimal ConsultationFee { get; set; }

        public int SpecialtyId { get; set; }
        public Specialty? Specialty { get; set; }

        public List<Appointment> Appointments { get; set; } = new();
    }
}
