using Microsoft.AspNetCore.Mvc;
using Service;

namespace CVSite.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SearchController: ControllerBase
    {

        private readonly IGitHubService _gitHubService;
        public SearchController(IGitHubService gitHubService)
        {
            _gitHubService = gitHubService;
        }

        [HttpGet]
        public async Task<IActionResult> Get(string?name=null,string? language=null,string? user=null)
        {
            var result = await _gitHubService.SearchRepositories(name, language, user);
            return Ok(result);
        }
    }
}
