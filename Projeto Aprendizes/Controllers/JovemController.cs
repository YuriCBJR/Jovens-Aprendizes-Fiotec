using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Projeto_Aprendizes.Data;

namespace Projeto_Aprendizes.Controllers
{
    [ApiController] // <-- Isso avisa que é uma API
    [Route("api/[controller]")] // <-- Isso define que o nome da rota é o nome da classe
    public class JovemController : Controller
    {
        private readonly AppDbContext _context;
        public JovemController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult GetJovem()
        {
            return Ok(_context.JovensAprendizes.Where(j => j.Disponibilidade == true).ToList());
        }
    }
}
