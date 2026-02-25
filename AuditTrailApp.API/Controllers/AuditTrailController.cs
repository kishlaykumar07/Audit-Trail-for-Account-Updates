using Microsoft.AspNetCore.Mvc;
using AuditTrailApp.Core.DTOs;
using AuditTrailApp.Core.Interfaces;

namespace AuditTrailApp.API.Controllers
{
    /// <summary>
    /// Controller for AuditTrail operations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuditTrailController : ControllerBase
    {
        private readonly IAuditTrailService _auditTrailService;
        private readonly ILogger<AuditTrailController> _logger;

        public AuditTrailController(
            IAuditTrailService auditTrailService,
            ILogger<AuditTrailController> logger)
        {
            _auditTrailService = auditTrailService ?? throw new ArgumentNullException(nameof(auditTrailService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Get all audit trails
        /// </summary>
        /// <returns>List of all audit trails</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<AuditTrailDto>>> GetAllAuditTrails()
        {
            try
            {
                var auditTrails = await _auditTrailService.GetAllAuditTrailsAsync();
                return Ok(auditTrails);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all audit trails");
                return StatusCode(500, "An error occurred while retrieving audit trails");
            }
        }

        /// <summary>
        /// Get audit trails for a specific account
        /// </summary>
        /// <param name="accountId">Account ID</param>
        /// <returns>List of audit trails for the account</returns>
        [HttpGet("account/{accountId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<AuditTrailDto>>> GetAuditTrailsByAccountId(int accountId)
        {
            try
            {
                var auditTrails = await _auditTrailService.GetAuditTrailsByAccountIdAsync(accountId);
                return Ok(auditTrails);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving audit trails for account {AccountId}", accountId);
                return StatusCode(500, "An error occurred while retrieving audit trails");
            }
        }

        /// <summary>
        /// Get audit trails by date range
        /// </summary>
        /// <param name="startDate">Start date</param>
        /// <param name="endDate">End date</param>
        /// <returns>List of audit trails within the date range</returns>
        [HttpGet("date-range")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<AuditTrailDto>>> GetAuditTrailsByDateRange(
            [FromQuery] DateTime startDate, 
            [FromQuery] DateTime endDate)
        {
            try
            {
                var auditTrails = await _auditTrailService.GetAuditTrailsByDateRangeAsync(startDate, endDate);
                return Ok(auditTrails);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid date range provided");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving audit trails by date range");
                return StatusCode(500, "An error occurred while retrieving audit trails");
            }
        }

        /// <summary>
        /// Get audit trails by modifier
        /// </summary>
        /// <param name="modifiedBy">Username who modified the account</param>
        /// <returns>List of audit trails by the specified modifier</returns>
        [HttpGet("modifier/{modifiedBy}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<AuditTrailDto>>> GetAuditTrailsByModifier(string modifiedBy)
        {
            try
            {
                var auditTrails = await _auditTrailService.GetAuditTrailsByModifierAsync(modifiedBy);
                return Ok(auditTrails);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Invalid modifier parameter");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving audit trails by modifier {ModifiedBy}", modifiedBy);
                return StatusCode(500, "An error occurred while retrieving audit trails");
            }
        }

        /// <summary>
        /// Create audit trail manually (typically done automatically via UpdateAccountBalance)
        /// </summary>
        /// <param name="auditTrailDto">Audit trail details</param>
        /// <returns>Created audit trail</returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<AuditTrailDto>> CreateAuditTrail([FromBody] AuditTrailDto auditTrailDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var createdAudit = await _auditTrailService.CreateAuditTrailAsync(auditTrailDto);
                return CreatedAtAction(
                    nameof(GetAuditTrailsByAccountId), 
                    new { accountId = createdAudit.AccountId }, 
                    createdAudit);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Invalid operation while creating audit trail");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating audit trail");
                return StatusCode(500, "An error occurred while creating the audit trail");
            }
        }
    }
}
