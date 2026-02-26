using AnimeCharacters.Dtos;
using AnimeCharacters.Models;

namespace AnimeCharacters.Repositories.Interfaces
{
    public interface IAnimeRepository
    {
        Task<IEnumerable<CharacterDto>> GetAllAsync();
        Task<AddCharacterDto> AddCharacterAsync(AddCharacterDto dto );

        Task<Characters> GetByIdAsync(int id);
        Task<bool> UpdateCharacterAsync(int id,Characters cha);
        Task<bool> DeleteCharacterAsync(int id);
    }
}
