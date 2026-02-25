using AuditTrailApp.Core.Entities;

namespace AuditTrailApp.Core.Interfaces
{
    /// <summary>
    /// Repository interface for AuditTrail data access
    /// </summary>
    public interface IAuditTrailRepository
    {
        Task<AuditTrail> AddAsync(AuditTrail auditTrail);
        Task<IEnumerable<AuditTrail>> GetByAccountIdAsync(int accountId);
        Task<IEnumerable<AuditTrail>> GetAllAsync();
        Task<IEnumerable<AuditTrail>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<AuditTrail>> GetByModifierAsync(string modifiedBy);
    }
}
