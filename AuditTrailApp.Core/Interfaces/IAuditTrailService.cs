using AuditTrailApp.Core.DTOs;

namespace AuditTrailApp.Core.Interfaces
{
    /// <summary>
    /// Service interface for AuditTrail operations
    /// </summary>
    public interface IAuditTrailService
    {
        /// <summary>
        /// Create an audit trail record
        /// </summary>
        Task<AuditTrailDto> CreateAuditTrailAsync(AuditTrailDto auditTrailDto);
        
        /// <summary>
        /// Get audit trails for a specific account
        /// </summary>
        Task<IEnumerable<AuditTrailDto>> GetAuditTrailsByAccountIdAsync(int accountId);
        
        /// <summary>
        /// Get all audit trails
        /// </summary>
        Task<IEnumerable<AuditTrailDto>> GetAllAuditTrailsAsync();
        
        /// <summary>
        /// Get audit trails within a date range
        /// </summary>
        Task<IEnumerable<AuditTrailDto>> GetAuditTrailsByDateRangeAsync(DateTime startDate, DateTime endDate);
        
        /// <summary>
        /// Get audit trails by user who modified
        /// </summary>
        Task<IEnumerable<AuditTrailDto>> GetAuditTrailsByModifierAsync(string modifiedBy);
    }
}
