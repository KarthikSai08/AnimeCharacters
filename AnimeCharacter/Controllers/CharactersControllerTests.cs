using AnimeCharacters.Controllers;
using AnimeCharacters.Data;
using AnimeCharacters.Dtos;
using AnimeCharacters.Repositories;
using AnimeCharacters.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Moq;
using Serilog;
using System;
using System.Collections.Generic;
using System.Text;

namespace AnimeCharacter.Tests.Controllers
{
    public class CharactersControllerTests
    {
        private readonly IAnimeRepository _repo;

        
        public CharactersControllerTests()
        { 

            var config = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json") // make sure this points to your DB
            .Build();

            var context = new DapperContext(config);

            _repo = new AnimeRepository(context);
        }
        [Fact]
        public async Task GetallAsync_returnsData()
        {
            var characters = await _repo.GetAllAsync();
           
            Assert.NotNull(characters);
            Assert.NotEmpty(characters);
            Console.WriteLine("GellAll Test Passed");
        }
        public async Task GetByIdAsync(int id)
        {
            var charById = await _repo.GetByIdAsync(id);

            Assert.NotNull(charById);
        }
        public async Task AddCharacterAsync(AddCharacterDto dto)
        {
            var Newchar = await _repo.AddCharacterAsync(dto);

            Assert.NotNull(Newchar);
        }
    }
}
