using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Octokit;
using Service;

namespace CVSite.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PortfolioController : ControllerBase
    {
        private readonly IGitHubService _gitHubService;
        public PortfolioController(IGitHubService gitHubService)
        {
            _gitHubService=gitHubService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result = await _gitHubService.GetPortfolio();
            return Ok(result);
        }
    }
}