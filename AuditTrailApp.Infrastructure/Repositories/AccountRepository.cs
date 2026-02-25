using Microsoft.EntityFrameworkCore;
using AuditTrailApp.Core.Entities;
using AuditTrailApp.Core.Interfaces;
using AuditTrailApp.Infrastructure.Data;

namespace AuditTrailApp.Infrastructure.Repositories
{
    /// <summary>
    /// Repository implementation for Account entity
    /// </summary>
    public class AccountRepository : IAccountRepository
    {
        private readonly ApplicationDbContext _context;

        public AccountRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Get account by ID
        /// </summary>
        public async Task<Account?> GetByIdAsync(int accountId)
        {
            return await _context.Accounts
                .FirstOrDefaultAsync(a => a.AccountId == accountId && a.IsActive);
        }

        /// <summary>
        /// Get all active accounts
        /// </summary>
        public async Task<IEnumerable<Account>> GetAllAsync()
        {
            return await _context.Accounts
                .Where(a => a.IsActive)
                .ToListAsync();
        }

        /// <summary>
        /// Add a new account
        /// </summary>
        public async Task<Account> AddAsync(Account account)
        {
            await _context.Accounts.AddAsync(account);
            await _context.SaveChangesAsync();
            return account;
        }

        /// <summary>
        /// Update existing account
        /// </summary>
        public async Task<bool> UpdateAsync(Account account)
        {
            _context.Accounts.Update(account);
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }

        /// <summary>
        /// Delete account (soft delete)
        /// </summary>
        public async Task<bool> DeleteAsync(int accountId)
        {
            var account = await _context.Accounts.FindAsync(accountId);
            if (account == null)
                return false;

            account.IsActive = false;
            var result = await _context.SaveChangesAsync();
            return result > 0;
        }

        /// <summary>
        /// Check if account exists
        /// </summary>
        public async Task<bool> ExistsAsync(int accountId)
        {
            return await _context.Accounts
                .AnyAsync(a => a.AccountId == accountId && a.IsActive);
        }
    }
}
