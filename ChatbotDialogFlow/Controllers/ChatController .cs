using ChatbotDialogFlow.Models;
using Microsoft.AspNetCore.Mvc;

namespace ChatbotDialogFlow.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChatController : Controller
    {
        private readonly DialogflowService _dialogflow;
        private readonly KnowledgeService _knowledge;

        public ChatController(DialogflowService dialogflow, KnowledgeService knowledge)
        {
            _dialogflow = dialogflow;
            _knowledge = knowledge;
        }

        [HttpGet("ui")]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Chat([FromBody] ChatRequest request)
        {
            try
            {
                var answer = _knowledge.GetAnswer(request.Message);

                if (string.IsNullOrEmpty(answer) || answer.Contains("I didn't get"))
                {
                    answer = await _dialogflow.DetectIntent(request.Message, request.SessionId);
                }

                return Ok(new { reply = answer ?? "No response" });
            }
            catch (Exception ex)
            {
                return Ok(new { reply = "ERROR: " + ex.Message });
            }
        }
    }
}
