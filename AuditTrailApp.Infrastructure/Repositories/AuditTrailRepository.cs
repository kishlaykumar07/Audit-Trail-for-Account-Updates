using Microsoft.EntityFrameworkCore;
using AuditTrailApp.Core.Entities;
using AuditTrailApp.Core.Interfaces;
using AuditTrailApp.Infrastructure.Data;

namespace AuditTrailApp.Infrastructure.Repositories
{
    /// <summary>
    /// Repository implementation for AuditTrail entity
    /// </summary>
    public class AuditTrailRepository : IAuditTrailRepository
    {
        private readonly ApplicationDbContext _context;

        public AuditTrailRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Add a new audit trail record
        /// </summary>
        public async Task<AuditTrail> AddAsync(AuditTrail auditTrail)
        {
            await _context.AuditTrails.AddAsync(auditTrail);
            await _context.SaveChangesAsync();
            return auditTrail;
        }

        /// <summary>
        /// Get audit trails for a specific account
        /// </summary>
        public async Task<IEnumerable<AuditTrail>> GetByAccountIdAsync(int accountId)
        {
            return await _context.AuditTrails
                .Include(a => a.Account)
                .Where(a => a.AccountId == accountId)
                .OrderByDescending(a => a.ModifiedDate)
                .ToListAsync();
        }

        /// <summary>
        /// Get all audit trails
        /// </summary>
        public async Task<IEnumerable<AuditTrail>> GetAllAsync()
        {
            return await _context.AuditTrails
                .Include(a => a.Account)
                .OrderByDescending(a => a.ModifiedDate)
                .ToListAsync();
        }

        /// <summary>
        /// Get audit trails within a date range
        /// </summary>
        public async Task<IEnumerable<AuditTrail>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.AuditTrails
                .Include(a => a.Account)
                .Where(a => a.ModifiedDate >= startDate && a.ModifiedDate <= endDate)
                .OrderByDescending(a => a.ModifiedDate)
                .ToListAsync();
        }

        /// <summary>
        /// Get audit trails by the user who modified them
        /// </summary>
        public async Task<IEnumerable<AuditTrail>> GetByModifierAsync(string modifiedBy)
        {
            return await _context.AuditTrails
                .Include(a => a.Account)
                .Where(a => a.ModifiedBy.ToLower() == modifiedBy.ToLower())
                .OrderByDescending(a => a.ModifiedDate)
                .ToListAsync();
        }
    }
}
