namespace DDP
{
    public class Patient
    {
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public DateTime DateOfBirth { get; set; }
        public uint MedicalRecordNumber { get; set; }
        public uint VisitNumber { get; set; }
        public string InsuranceProvider { get; set; }
    }
}
