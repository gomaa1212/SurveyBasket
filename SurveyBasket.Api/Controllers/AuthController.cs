using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SurveyBasket.Api.Authentication;
using SurveyBasket.Api.Contracts.Authentication;
using SurveyBasket.Api.Services;

namespace SurveyBasket.Api.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
        
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request, CancellationToken cancellationToken)
        {
            
            var tokenResponse = await _authService.GetTokenAsync(request.Email, request.Password, cancellationToken);
            if (tokenResponse == null)
            {
                return BadRequest(new { message = "Invalid email or password" });
            }
            return Ok(tokenResponse);
        }
        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken(RefreshTokenRequest request, CancellationToken cancellationToken)
        {
            var tokenResponse = await _authService.GetRefreshTokenAsync(request.Token, request.RefreshToken, cancellationToken);
            if (tokenResponse == null)
            {
                return BadRequest(new { message = "Invalid token or refresh token" });
            }
            return Ok(tokenResponse);
        }
        [HttpPost("revoke-refresh-token")]
        public async Task<IActionResult> RevokeRefreshToken(RefreshTokenRequest request, CancellationToken cancellationToken)
        {
            var isRevoked = await _authService.RevokeRefreshTokenAsync(request.Token, request.RefreshToken, cancellationToken);
            if (!isRevoked)
            {
                return BadRequest(new { message = "Invalid token or refresh token" });
            }
            return Ok(new { message = "Refresh token revoked successfully" });
        }

    }
}
