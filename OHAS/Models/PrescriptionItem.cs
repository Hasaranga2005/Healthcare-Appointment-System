namespace OHAS.Models
{
    public class PrescriptionItem
    {
        public int PrescriptionItemId { get; set; }

        public int PrescriptionId { get; set; }
        public Prescription? Prescription { get; set; }

        public string DrugName { get; set; } = string.Empty;
        public string Dosage { get; set; } = string.Empty;
        public string Frequency { get; set; } = string.Empty;
    }
}
