using CompanyEmployees.Models;
using CompanyEmployees.Services;
using Microsoft.AspNetCore.Mvc;

namespace CompanyEmployees.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GamesController : ControllerBase
    {
        private readonly IPlayerGenerator _playerGenerator;

        public GamesController([FromKeyedServices("player")] IPlayerGenerator playerGenerator)
        {
            this._playerGenerator = playerGenerator;
        }

        [HttpGet]
        public Player Get()
        {
            // No se usa NEW. Es decir que no se está instanciando la clase, no se reserva memoria
            var newPlayer = _playerGenerator.CreateNewPlayer();

            return newPlayer;
        }
    }
}
