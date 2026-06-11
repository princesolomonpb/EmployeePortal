using AuthService.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VaultController : ControllerBase
    {
        private readonly VaultService _vaultService;

        public VaultController(VaultService vaultService)
        {
            _vaultService = vaultService;
        }

        [HttpGet]
        public async Task<IActionResult> GetSecret()
        {
            var secret = await _vaultService.GetJwtSecret();

            return Ok(secret);
        }
    }
}
