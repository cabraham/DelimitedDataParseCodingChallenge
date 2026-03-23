namespace DDP
{
    public sealed class PatientParseResult
    {
        public int LineIndex { get; set; }
        public string RawLine { get; set; }
        public bool Success => Patient != null && FailureReason == ParseFailureReason.None;
        public Patient Patient { get; }
        public ParseFailureReason FailureReason { get; set; }

        private PatientParseResult(int lineIndex, string rawLine, Patient? patient, ParseFailureReason failureReason)
        {
            LineIndex = lineIndex;
            RawLine = rawLine;
            Patient = patient;
            FailureReason = failureReason;
        }

        public static PatientParseResult Ok(int index, string rawLine, Patient patient) => new PatientParseResult(index, rawLine, patient, ParseFailureReason.None);
        public static PatientParseResult Fail(int index, string rawLine, ParseFailureReason reason) => new PatientParseResult(index, rawLine, null, reason);
    }
}
