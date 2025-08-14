using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using RemittanceAPI.Services;
using RemittanceAPI.DTOs;
using System.Security.Claims;

namespace RemittanceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DialogFlowController : ControllerBase
    {
        private readonly IDialogFlowService _dialogFlowService;

        public DialogFlowController(IDialogFlowService dialogFlowService)
        {
            _dialogFlowService = dialogFlowService;
        }

        [HttpPost("webhook")]
        [AllowAnonymous]
        public async Task<IActionResult> Webhook([FromBody] DialogFlowWebhookRequest request)
        {
            try
            {
                var userId = GetUserIdFromSession(request.Session) ?? 1;
                var response = await _dialogFlowService.HandleWebhookAsync(request, userId);
                return Ok(new
                {
                    fulfillmentText = response.FulfillmentText,
                    fulfillmentMessages = CreateFulfillmentMessages(response)
                });
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    fulfillmentText = "Sorry! I encountered as error while processing your request.",

                });
            }
        }

        [HttpPost("detect-intent")]

        public async Task<IActionResult> DetectIntent([FromBody] DetectIntentRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                var response = await _dialogFlowService.DetectIntentAsync(request, userId);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return Ok(new
                {
                    fulfillmentText = "Sorry! I encountered an error while processing your request.",
                });
            }
        }

        private int? GetUserIdFromSession(string session)
        {

            var parts = session.Split('/');
            if (parts.Length > 4 && int.TryParse(parts[4], out var userId))
            {
                return userId;
            }
            return null;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim ?? "0");

        }
        private object[] CreateFulfillmentMessages(DialogFlowResponse response)
        {
            var messages = new List<object>()
            {
                new
                {
                    text = new
                    {
                        text = new[] { response.FulfillmentText }
                    }
                }
            };
            if (response.QuickReplies?.Any() == true)
            {
                messages.Add(new
                {
                    quickReplies = new
                    {
                        title = "Quick Options",
                        quickReplies = response.QuickReplies
                    }
                });
            }
            return messages.ToArray();

        }
    }
}