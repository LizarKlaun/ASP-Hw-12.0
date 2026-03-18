using ASP_Hw_12._0.Services;
using Microsoft.AspNetCore.Mvc;

namespace ASP_Hw_12._0.Controllers
{
    [ApiController]
    [Route("api/token")]
    public class TokenController : ControllerBase
    {
        private readonly ITokenService _tokenService;

        public TokenController(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        [HttpGet]
        public IActionResult GetToken()
        {
            return Ok(new
            {
                accessToken = _tokenService.GenerateAccessToken(),
                expiresIn = _tokenService.GetExpiration()
            });
        }
    }
}
