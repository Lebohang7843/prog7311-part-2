namespace PROGPOE.Models
{
    public enum ContractStatus
    {
        Draft,
        Active,
        Expired,
        OnHold
    }

    public class Contract
    {
        public int Id { get; set; }

        // ✅ Foreign key
        public int ClientId { get; set; }

        // ✅ Navigation property (NOT required)
        public Client? Client { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public ContractStatus Status { get; set; }

        // ✅ Make nullable (file might not be uploaded yet)
        public string? AgreementFilePath { get; set; }

        // ✅ Initialize list to avoid null errors
        public List<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();
    }
}