using RemittanceAPI.DTOs;

namespace RemittanceAPI.Services
{
    public interface IDialogFlowService
    {
        Task<DialogFlowResponse> ProcessWebhookAsync(DialogFlowWebhookRequest request, int userId);
        Task<DialogFlowResponse> DetectIntentAsync(string message, string sessionId, int userId);
    }
}