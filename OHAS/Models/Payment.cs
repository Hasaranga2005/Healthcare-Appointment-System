using System;

namespace OHAS.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }

        public int AppointmentId { get; set; }
        public Appointment? Appointment { get; set; }

        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        public string PaymentMethod { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
    }
}
