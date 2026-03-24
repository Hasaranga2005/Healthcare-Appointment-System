using System;
using System.ComponentModel.DataAnnotations;

namespace OHAS.Models
{
    public class ConsultationNote
    {
        [Key]
        public int NoteId { get; set; }

        [Required]
        public int AppointmentId { get; set; }
        public Appointment? Appointment { get; set; }

        [Required]
        public int PatientId { get; set; }
        public Patient? Patient { get; set; }

        [Required]
        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        [Required, MaxLength(1000)]
        public string Content { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? FollowUp { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
