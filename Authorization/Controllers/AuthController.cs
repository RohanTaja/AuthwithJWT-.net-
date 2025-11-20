using Authorization.Entities;
using Authorization.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Configuration;
using Authorization.Services;
using Microsoft.AspNetCore.Authorization;

namespace Authorization.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        public AuthController(IAuthService service)
        {
            this.service = service;
        }
        private readonly IAuthService service;

        [HttpPost("register")]
        public async Task<ActionResult<User?>> Register(UserDto request)
        {
            var user = await service.RegisterAsync(request);
            if (user == null)
            {
                return BadRequest("User already exists.");
            }
            return Ok(user);
        }
        [HttpPost("login")]
        public async Task<ActionResult<TokenRefreshDto?>> login(UserDto request)
        {
            var token = await service.loginAsync(request);
            if (token is null)
            {
                return BadRequest("Wrong username or password.");
            }
            return Ok(token);
        }
        [HttpPost("refreshToken")]
        public async Task<ActionResult<TokenRefreshDto?>> RefreshToken(RefreshTokenRequestDto request)
        {
            var token = await service.RefreshTokenAsync(request);
            if (token is null)
            {
                return BadRequest("Wrong username or password.");
            }
            return Ok(token);
        }
        [HttpGet("Auth-Endpoint")]
        [Authorize]
        public ActionResult AuthCheck()
        {
            return Ok();
        }
        [HttpGet("Admin-Endpoint")]
        [Authorize(Roles ="admin")]
        public ActionResult AdminCheck()
        {
            return Ok();
        }
    }
}
