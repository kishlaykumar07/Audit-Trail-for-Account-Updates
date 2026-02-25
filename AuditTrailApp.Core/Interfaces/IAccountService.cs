using AuditTrailApp.Core.DTOs;

namespace AuditTrailApp.Core.Interfaces
{
    /// <summary>
    /// Service interface for Account operations
    /// </summary>
    public interface IAccountService
    {
        /// <summary>
        /// Get account by ID
        /// </summary>
        Task<AccountDto?> GetAccountByIdAsync(int accountId);
        
        /// <summary>
        /// Get all accounts
        /// </summary>
        Task<IEnumerable<AccountDto>> GetAllAccountsAsync();
        
        /// <summary>
        /// Create a new account
        /// </summary>
        Task<AccountDto> CreateAccountAsync(AccountDto accountDto);
        
        /// <summary>
        /// Update account balance and create audit trail
        /// </summary>
        Task<bool> UpdateAccountBalanceAsync(UpdateBalanceRequestDto request);
        
        /// <summary>
        /// Delete account
        /// </summary>
        Task<bool> DeleteAccountAsync(int accountId);
    }
}
