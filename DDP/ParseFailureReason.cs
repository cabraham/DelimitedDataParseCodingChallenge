namespace DDP
{
    public enum ParseFailureReason
    {
        None,
        EmptyRow,
        InvalidFieldCount,
        InvalidDateOfBirth,
        InvalidMedicalRecordNumber,
        InvalidVisitNumber
    }
}
