using AuditTrailApp.Core.DTOs;
using AuditTrailApp.Core.Entities;
using AuditTrailApp.Core.Interfaces;

namespace AuditTrailApp.Services.Implementations
{
    /// <summary>
    /// Service implementation for Account operations
    /// Handles business logic and coordinates between repositories
    /// </summary>
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepository;
        private readonly IAuditTrailRepository _auditTrailRepository;

        public AccountService(
            IAccountRepository accountRepository, 
            IAuditTrailRepository auditTrailRepository)
        {
            _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
            _auditTrailRepository = auditTrailRepository ?? throw new ArgumentNullException(nameof(auditTrailRepository));
        }

        /// <summary>
        /// Get account by ID
        /// </summary>
        public async Task<AccountDto?> GetAccountByIdAsync(int accountId)
        {
            var account = await _accountRepository.GetByIdAsync(accountId);
            if (account == null)
                return null;

            return MapToDto(account);
        }

        /// <summary>
        /// Get all accounts
        /// </summary>
        public async Task<IEnumerable<AccountDto>> GetAllAccountsAsync()
        {
            var accounts = await _accountRepository.GetAllAsync();
            return accounts.Select(MapToDto);
        }

        /// <summary>
        /// Create a new account
        /// </summary>
        public async Task<AccountDto> CreateAccountAsync(AccountDto accountDto)
        {
            var account = new Account
            {
                AccountNumber = accountDto.AccountNumber,
                AccountHolderName = accountDto.AccountHolderName,
                Balance = accountDto.Balance,
                CreatedDate = DateTime.UtcNow,
                IsActive = true
            };

            var createdAccount = await _accountRepository.AddAsync(account);
            return MapToDto(createdAccount);
        }

        /// <summary>
        /// Update account balance and create audit trail
        /// This is the core method that updates balance and records audit trail
        /// </summary>
        public async Task<bool> UpdateAccountBalanceAsync(UpdateBalanceRequestDto request)
        {
            // Validate account exists
            var account = await _accountRepository.GetByIdAsync(request.AccountId);
            if (account == null)
            {
                throw new InvalidOperationException($"Account with ID {request.AccountId} not found");
            }

            // Store old balance for audit trail
            decimal oldBalance = account.Balance;

            // Validate that balance is actually changing
            if (oldBalance == request.NewBalance)
            {
                throw new InvalidOperationException("New balance is same as current balance. No update needed.");
            }

            // Update account balance
            account.Balance = request.NewBalance;
            account.LastModifiedDate = DateTime.UtcNow;

            // Update the account in database
            bool accountUpdated = await _accountRepository.UpdateAsync(account);

            if (!accountUpdated)
            {
                throw new InvalidOperationException("Failed to update account balance");
            }

            // Create audit trail record
            var auditTrail = new AuditTrail
            {
                AccountId = request.AccountId,
                OldBalance = oldBalance,
                NewBalance = request.NewBalance,
                ModifiedBy = request.ModifiedBy,
                ModifiedDate = DateTime.UtcNow
            };

            // Save audit trail
            await _auditTrailRepository.AddAsync(auditTrail);

            return true;
        }

        /// <summary>
        /// Delete account (soft delete by marking as inactive)
        /// </summary>
        public async Task<bool> DeleteAccountAsync(int accountId)
        {
            var account = await _accountRepository.GetByIdAsync(accountId);
            if (account == null)
                return false;

            account.IsActive = false;
            return await _accountRepository.UpdateAsync(account);
        }

        /// <summary>
        /// Helper method to map Account entity to AccountDto
        /// </summary>
        private AccountDto MapToDto(Account account)
        {
            return new AccountDto
            {
                AccountId = account.AccountId,
                AccountNumber = account.AccountNumber,
                AccountHolderName = account.AccountHolderName,
                Balance = account.Balance,
                CreatedDate = account.CreatedDate,
                LastModifiedDate = account.LastModifiedDate,
                IsActive = account.IsActive
            };
        }
    }
}
