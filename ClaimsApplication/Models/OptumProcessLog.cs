namespace ClaimsApplication.Models
{
    public class OptumProcessLog
    {
        public string? SourceFileName { get; set; }

        public long EventId {  get; set; } = 0;

        public long TotalClaimLines { get; set; } = 0;

        public long DuplicateClaimLines { get; set; } = 0;

        public long DataIssueClaimLines { get; set; } = 0;
    }
}
