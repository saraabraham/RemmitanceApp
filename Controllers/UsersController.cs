using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using RemittanceAPI.Services;
using RemittanceAPI.DTOs;

namespace RemittanceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }


        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            try
            {
                var userId = GetCurrentUserId();
                var userProfile = await _userService.GetUserProfileAsync(userId);

                return Ok(userProfile);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = "An error occurred while retrieving the user profile.",
                    error = ex.Message
                });
            }

        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateUserProfile updateDto)
        {
            try
            {
                var userId = GetCurrentUserId();
                var updatedProfile = await _userService.UpdateUserProfileAsync(updateDto, userId);

                return Ok(updatedProfile);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = "An error occurred while updating the user profile.",
                    error = ex.Message
                });
            }
        }

        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto changePasswordDto)
        {
            try
            {
                var userId = GetCurrentUserId();
                await _userService.ChangePasswordAsync(changePasswordDto, userId);
                return Ok(new { message = "Password changed successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = "An error occurred while changing the password.",
                    error = ex.Message
                });
            }
        }
        [HttpPost("upload-kyc")]
        public async Task<IActionResult> UploadKYC([FromForm] UploadKYCDocumentDto uploadKYCDocumentDto)
        {
            try
            {
                var userId = GetCurrentUserId();
                var result = await _userService.UploadKYCAsync(uploadKYCDocumentDto, userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = "An error occurred while uploading KYC documents.",
                    error = ex.Message
                });
            }
        }

        [HttpGet("kyc-documents")]
        public async Task<IActionResult> GetKYCDocuments()
        {
            try
            {
                var userId = GetCurrentUserId();
                var documents = await _userService.GetKYCDocumentsAsync(userId);
                return Ok(documents);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = "An error occurred while retrieving KYC documents.",
                    error = ex.Message
                });
            }
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim ?? "0");

        }
    }
}