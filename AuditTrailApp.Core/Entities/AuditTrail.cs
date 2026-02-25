namespace AuditTrailApp.Core.Entities
{
    /// <summary>
    /// AuditTrail entity for tracking account balance changes
    /// </summary>
    public class AuditTrail
    {
        public int AuditId { get; set; }
        public int AccountId { get; set; }
        public decimal OldBalance { get; set; }
        public decimal NewBalance { get; set; }
        public string ModifiedBy { get; set; } = string.Empty;
        public DateTime ModifiedDate { get; set; }
        
        // Navigation property
        public Account? Account { get; set; }
    }
}
