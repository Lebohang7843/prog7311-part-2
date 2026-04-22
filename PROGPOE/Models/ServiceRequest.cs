namespace PROGPOE.Models
{
    public class ServiceRequest
    {
        public int Id { get; set; }

        // ✅ Foreign key
        public int ContractId { get; set; }

        // ✅ Navigation property (NOT required)
        public Contract? Contract { get; set; }

        // ✅ Allow null safety
        public string? Description { get; set; }

        public decimal CostUSD { get; set; }

        public decimal CostZAR { get; set; }

        // ✅ Allow null or make enum later
        public string? Status { get; set; }
    }
}