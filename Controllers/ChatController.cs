using Microsoft.AspNetCore.Mvc;
using SmartDocsRAG.API.Models;
using SmartDocsRAG.API.Services.Interfaces;

namespace SmartDocsRAG.API.Controllers
{
    [ApiController]
    [Route("api/chat")]
    public class ChatController : ControllerBase
    {
        private readonly IRagService _ragService;

        public ChatController(IRagService ragService)
        {
            _ragService = ragService;
        }

        [HttpPost]
        public async Task<IActionResult> Ask([FromBody] ChatRequest request)
        {
            var answer = await _ragService.AskAsync(request.Query);
            return Ok(answer);
        }
    }
}
