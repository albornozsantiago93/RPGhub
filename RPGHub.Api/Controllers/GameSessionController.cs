using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RPGHub.Common;
using RPGHub.Domain;

namespace RPGHub.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class GameSessionController : BaseController
    {

        private static readonly HttpClient Client = new HttpClient();
        private GameSessionMapper _mapper;

        public GameSessionController(ISqlContext context, ILogicProxy logicProxy, IHttpContextAccessor httpContextAccessor)
            : base(context, new GameSessionMapper(logicProxy), httpContextAccessor, logicProxy)
        {
            _mapper = new GameSessionMapper(logicProxy);
        }

        [HttpGet]
        public async Task<ActionResult<List<GetGameSessionModel>>> GetGameSessions()
        {
            var sessions = await Logic.GameSessionLogic.GetGameSessions();
            return Ok(sessions.Select(session => new GetGameSessionModel
            {
                Id = session.Id,
                Title = session.Title,
                Description = session.Description,
                ScheduledDate = session.ScheduledDate,
                Status = session.Status.ToString()
            }).ToList());
        }

        [HttpPost()]
        public async Task<ActionResult> CreateGameSession(CreateGameSessionModel model)
        {
            Guid ? userId = GetCurrentUserId();
            if ( userId ==  null) return BadRequest("User is mandatory");

            GameSession gameSession = await _mapper.MapCreateGameSessionModelToGameSession(model);

            await Logic.GameSessionLogic.CreateGameSession(gameSession, userId.Value);

            return Ok();
        }

        [HttpPost("{gameSessionId}/addPlayer")]
        public async Task<ActionResult> AddPlayerToGameSession(AddPlayerToGameSessionModel model, Guid gameSessionId)
        {
            Guid? userId = GetCurrentUserId();
            if (userId == null) return BadRequest("User is mandatory");

            await Logic.GameSessionLogic.AddPlayerToGameSession(gameSessionId, model.CharacterId, model.Role, userId.Value);

            return Ok();
        }

        [HttpPut("{gameSessionId}/closeGameSession")]
        public async Task<ActionResult> CloseGameSession(Guid gameSessionId)
        {
            await Logic.GameSessionLogic.CloseGameSession(gameSessionId);

            return Ok();
        }


    }
}
