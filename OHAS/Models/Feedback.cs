namespace OHAS.Models
{
    public class Feedback
    {
        public int FeedbackId { get; set; }

        public int AppointmentId { get; set; }
        public Appointment? Appointment { get; set; }

        public int PatientId { get; set; }
        public Patient? Patient { get; set; }

        public string? Comment { get; set; }
        public int Rating { get; set; }
    }
}
