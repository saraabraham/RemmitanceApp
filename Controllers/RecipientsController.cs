using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using RemittanceAPI.DTOs;
using RemittanceAPI.Services;

namespace RemittanceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RecipientsController : ControllerBase
    {
        private readonly IRecipientService _recipientService;

        public RecipientsController(IRecipientService recipientService)
        {
            _recipientService = recipientService;
        }

        [HttpGet]
        public async Task<IActionResult> GetRecipients()
        {
            try
            {
                var userId = GetCurrentUserId();
                var recipients = await _recipientService.GetRecipientsAsync(userId);
                return Ok(recipients);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }

        }

        [HttpPost]
        public async Task<IActionResult> CreateRecipient([FromBody] CreateRecipientDto recipientDto)
        {
            try
            {

                var userId = GetCurrentUserId();
                var recipient = await _recipientService.CreateRecipientAsync(recipientDto, userId);
                return Ok(recipient);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRecipient(int id)
        {
            try
            {
                var userId = GetCurrentUserId();
                var recipient = await _recipientService.GetRecipientAsync(id, userId);

                return Ok(recipient);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRecipient(int id, [FromBody] UpdateRecipientDto recipientDto)
        {
            try
            {
                var userId = GetCurrentUserId();
                var updatedRecipient = await _recipientService.UpdateRecipientAsync(id, recipientDto, userId);
                return Ok(updatedRecipient);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRecipient(int id)
        {
            try
            {
                var userId = GetCurrentUserId();
                await _recipientService.DeleteRecipientAsync(id, userId);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

}