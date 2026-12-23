using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RPGHub.Common;
using RPGHub.Domain;

namespace RPGHub.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class CharacterController : BaseController
    {

        private readonly ILogger<CharacterController> _logger;
        private CharacterMapper _mapper;

        public CharacterController(ILogger<CharacterController> logger, ISqlContext context, ILogicProxy logicProxy, IHttpContextAccessor httpContextAccessor)
            : base(context, new CharacterMapper(logicProxy), httpContextAccessor, logicProxy)
        {
            _logger = logger;
            _mapper = new CharacterMapper(logicProxy);
        }

        [HttpPost()]
        public async Task<ActionResult> CreateCharacter(CreateCharacterModel model)
        {
            Guid ? guid = GetCurrentUserId();
            string msg = string.Empty;

            Character character = await _mapper.MapCharacterModelToEntity(model, guid.Value);


            if(Logic.CharacterLogic.CharacterCreate(character, guid.Value, out msg))
            {
                Logic.CharacterLogic.AddCharacterToUser(character, guid.Value, out msg); return Ok();
            }
            return BadRequest(msg);
        }

        [HttpGet("{characterId}")]
        public async Task<ActionResult<GetCharacterModel>> GetCharacterById(Guid characterId)
        {
            Character character = await Logic.CharacterLogic.GetCharacterById(characterId);

            if (character == null)
                return NotFound();

            if (character.UserId != GetCurrentUserId())
                return Forbid();

            GetCharacterModel model = _mapper.MapTo<GetCharacterModel>(character, CurrentLanguage);

            return Ok(model);
        }

        [HttpGet("mine")]
        public async Task<ActionResult<List<GetCharacterModel>>> GetMyCharacters()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Unauthorized();

            var characters = await Logic.CharacterLogic.GetCharactersByUserId(userId.Value);
            return Ok(_mapper.MapTo<List<GetCharacterModel>>(characters, CurrentLanguage));
        }

        [HttpGet()]
        public async Task<ActionResult<List<GetCharacterModel>>> GetCharacters()
        {
            List<Character> characters = await Logic.CharacterLogic.GetCharacters();

            List<GetCharacterModel> ret = _mapper.MapTo<List<GetCharacterModel>>(characters, CurrentLanguage);

            return Ok(ret);
        }

    }
}
