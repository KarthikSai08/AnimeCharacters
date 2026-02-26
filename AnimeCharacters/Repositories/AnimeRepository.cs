using AnimeCharacters.Data;
using AnimeCharacters.Dtos;
using AnimeCharacters.Models;
using AnimeCharacters.Repositories.Interfaces;
using Dapper;
using System;

namespace AnimeCharacters.Repositories
{

    public class AnimeRepository : IAnimeRepository
    {
        private readonly DapperContext _context;

        public AnimeRepository(DapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CharacterDto>> GetAllAsync()
        {
            var sql = "SELECT * FROM AnimeCharacters";
            using var conn = _context.CreateConnection();
            return await conn.QueryAsync<CharacterDto>(sql);
            
        }
        public async Task<AddCharacterDto> AddCharacterAsync(AddCharacterDto dto)
        {
            var sql = @"INSERT INTO AnimeCharacters (Name,Power,Role,AnimeName)
                        VALUES (@Name,@Power,@Role,@AnimeName)";
            using var conn = _context.CreateConnection();
            return await conn.ExecuteScalarAsync<AddCharacterDto>(sql, dto);
        }

        public async Task<Characters?> GetByIdAsync(int id)
        {
            var sql = @"SELECT * FROM AnimeCharacters
                        WHERE Id = @Id";
            using var conn = _context.CreateConnection();
            return await conn.QueryFirstOrDefaultAsync<Characters>(sql ,new { Id = id}) ;
        }


        public Task<bool> DeleteCharacterAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateCharacterAsync(int id, Characters cha)
        {
            var sql = @"UPDATE AnimeCharacters
                        SET 
                            Name = @Name,
                            Power = @Power,
                            Role = @Role,
                            AnimeName= @AnimeName
                        WHERE Id = @Id";
            using var conn = _context.CreateConnection();
            return await conn.ExecuteScalarAsync<bool>(sql, cha);
        }
    }
}
