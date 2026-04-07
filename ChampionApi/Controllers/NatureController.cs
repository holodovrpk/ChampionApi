using ChampionApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChampionApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NatureController : ControllerBase
    {
        // Контекст базы данных (Entity Framework)
        private NatureContext db;

        // Конструктор контроллера
        // Через Dependency Injection получаем контекст БД
        public NatureController(NatureContext _db)
        {
            db = _db;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginUser request)
        {
            if (request == null)
                return BadRequest();

            var user = db.Users
                .FirstOrDefault(x =>
                    x.Login == request.Login &&
                    x.PasswordHash == request.Password);

            if (user == null)
                return Unauthorized("Неверный логин или пароль");

            return Ok(user);
        }

       [HttpGet("workpart")]
        public IActionResult GetParts()
        {
            var parts = db.WorkParts.Include(p => p.Order).ToList();
                

            if (parts == null)
                return NotFound();

            return Ok(parts);
        }

    }
}
