using AnimeCharacters.Dtos;
using AnimeCharacters.Models;
using AnimeCharacters.Repositories.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Serilog;

namespace AnimeCharacters.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CharactersController : ControllerBase
    {
        private readonly IAnimeRepository _repo;
        private readonly IMemoryCache _cache;
        public CharactersController(IAnimeRepository repo,IMemoryCache cache)
        {
            _cache = cache;
            _repo = repo;
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            const string cacheKey = "Anime_Character_All";

            if(!_cache.TryGetValue(cacheKey, out IEnumerable<CharacterDto> cha))
            {
                Console.WriteLine("Cache Miss -> Fetching From Db");

                cha = await _repo.GetAllAsync();

                var options = new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(3),
                    SlidingExpiration = TimeSpan.FromSeconds(60)

                };
                _cache.Set(cacheKey, cha, options);
            }
            else
            {
                Console.WriteLine("Cache Hit -> Returning from memory ");
            }
                return Ok(cha);
        }
        [HttpPost]
        public async Task<IActionResult> Add(AddCharacterDto dto)
        {
            Log.Information("The Character {Name} with {Id} is Added sucessfully",dto.Id,dto.Name);
            await _repo.AddCharacterAsync(dto);
            return Ok("Character Added Sucessfully!!!");
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Characters>> GetById(int id)
        {

            var character = await _repo.GetByIdAsync(id);
            if(character == null)
            {
                Log.Warning("The character with the id you requested is not available");
                return NotFound("This character does not exists in the database");
            }
            Log.Information("The character retrieved Sucessfullt {@Character} ", character);
            return Ok(character);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCharacterAsync(int id,Characters cha)
        {
            var existingChar = await _repo.GetByIdAsync(id);
            var oldName = existingChar.Name;
            var updated = await _repo.UpdateCharacterAsync(id, cha);

            if(updated == true)
            {
                Log.Error("Failed to Update Character with {Id}",id);
                return BadRequest("You have made some error!!");
            }
            Log.Information("Character with Id : {Id} Where{@Before} is Updated to {@After}",id,existingChar,cha);
            return Ok(cha);
        }
    }
}
