using AuditTrailApp.Core.Entities;

namespace AuditTrailApp.Core.Interfaces
{
    /// <summary>
    /// Repository interface for Account data access
    /// </summary>
    public interface IAccountRepository
    {
        Task<Account?> GetByIdAsync(int accountId);
        Task<IEnumerable<Account>> GetAllAsync();
        Task<Account> AddAsync(Account account);
        Task<bool> UpdateAsync(Account account);
        Task<bool> DeleteAsync(int accountId);
        Task<bool> ExistsAsync(int accountId);
    }
}
