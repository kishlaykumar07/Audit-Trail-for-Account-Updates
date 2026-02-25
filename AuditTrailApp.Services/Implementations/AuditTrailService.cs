using AuditTrailApp.Core.DTOs;
using AuditTrailApp.Core.Entities;
using AuditTrailApp.Core.Interfaces;

namespace AuditTrailApp.Services.Implementations
{
    /// <summary>
    /// Service implementation for AuditTrail operations
    /// Handles business logic for audit trail management
    /// </summary>
    public class AuditTrailService : IAuditTrailService
    {
        private readonly IAuditTrailRepository _auditTrailRepository;
        private readonly IAccountRepository _accountRepository;

        public AuditTrailService(
            IAuditTrailRepository auditTrailRepository,
            IAccountRepository accountRepository)
        {
            _auditTrailRepository = auditTrailRepository ?? throw new ArgumentNullException(nameof(auditTrailRepository));
            _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
        }

        /// <summary>
        /// Create an audit trail record
        /// </summary>
        public async Task<AuditTrailDto> CreateAuditTrailAsync(AuditTrailDto auditTrailDto)
        {
            // Validate account exists
            bool accountExists = await _accountRepository.ExistsAsync(auditTrailDto.AccountId);
            if (!accountExists)
            {
                throw new InvalidOperationException($"Account with ID {auditTrailDto.AccountId} does not exist");
            }

            var auditTrail = new AuditTrail
            {
                AccountId = auditTrailDto.AccountId,
                OldBalance = auditTrailDto.OldBalance,
                NewBalance = auditTrailDto.NewBalance,
                ModifiedBy = auditTrailDto.ModifiedBy,
                ModifiedDate = DateTime.UtcNow
            };

            var createdAudit = await _auditTrailRepository.AddAsync(auditTrail);
            return await MapToDtoWithAccountInfo(createdAudit);
        }

        /// <summary>
        /// Get audit trails for a specific account
        /// </summary>
        public async Task<IEnumerable<AuditTrailDto>> GetAuditTrailsByAccountIdAsync(int accountId)
        {
            var auditTrails = await _auditTrailRepository.GetByAccountIdAsync(accountId);
            var auditDtos = new List<AuditTrailDto>();

            foreach (var audit in auditTrails)
            {
                auditDtos.Add(await MapToDtoWithAccountInfo(audit));
            }

            return auditDtos;
        }

        /// <summary>
        /// Get all audit trails
        /// </summary>
        public async Task<IEnumerable<AuditTrailDto>> GetAllAuditTrailsAsync()
        {
            var auditTrails = await _auditTrailRepository.GetAllAsync();
            var auditDtos = new List<AuditTrailDto>();

            foreach (var audit in auditTrails)
            {
                auditDtos.Add(await MapToDtoWithAccountInfo(audit));
            }

            return auditDtos;
        }

        /// <summary>
        /// Get audit trails within a date range
        /// </summary>
        public async Task<IEnumerable<AuditTrailDto>> GetAuditTrailsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            if (startDate > endDate)
            {
                throw new ArgumentException("Start date cannot be greater than end date");
            }

            var auditTrails = await _auditTrailRepository.GetByDateRangeAsync(startDate, endDate);
            var auditDtos = new List<AuditTrailDto>();

            foreach (var audit in auditTrails)
            {
                auditDtos.Add(await MapToDtoWithAccountInfo(audit));
            }

            return auditDtos;
        }

        /// <summary>
        /// Get audit trails by user who modified
        /// </summary>
        public async Task<IEnumerable<AuditTrailDto>> GetAuditTrailsByModifierAsync(string modifiedBy)
        {
            if (string.IsNullOrWhiteSpace(modifiedBy))
            {
                throw new ArgumentException("ModifiedBy cannot be null or empty", nameof(modifiedBy));
            }

            var auditTrails = await _auditTrailRepository.GetByModifierAsync(modifiedBy);
            var auditDtos = new List<AuditTrailDto>();

            foreach (var audit in auditTrails)
            {
                auditDtos.Add(await MapToDtoWithAccountInfo(audit));
            }

            return auditDtos;
        }

        /// <summary>
        /// Helper method to map AuditTrail entity to AuditTrailDto with account information
        /// </summary>
        private async Task<AuditTrailDto> MapToDtoWithAccountInfo(AuditTrail auditTrail)
        {
            var account = await _accountRepository.GetByIdAsync(auditTrail.AccountId);

            return new AuditTrailDto
            {
                AuditId = auditTrail.AuditId,
                AccountId = auditTrail.AccountId,
                OldBalance = auditTrail.OldBalance,
                NewBalance = auditTrail.NewBalance,
                ModifiedBy = auditTrail.ModifiedBy,
                ModifiedDate = auditTrail.ModifiedDate,
                AccountNumber = account?.AccountNumber,
                AccountHolderName = account?.AccountHolderName
            };
        }
    }
}
