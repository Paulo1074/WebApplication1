// === CONTROLLER ===
// Exposição dos endpoints da API (POST e GET)
using Microsoft.AspNetCore.Mvc;
using CartasPapaiNoelAPI.Models;
using WebApplication1.Repository;

namespace CartasPapaiNoelAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartasController : ControllerBase
    {
        private readonly ICartaRepository _repository;

        public CartasController(ICartaRepository repository)
        {
            _repository = repository;
        }

        // POST: api/cartas
        [HttpPost]
        public IActionResult Post([FromBody] Carta carta)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _repository.Adicionar(carta);
            return CreatedAtAction(nameof(Get), new { id = carta.Id }, carta);
        }

        // GET: api/cartas
        [HttpGet]
        public IActionResult Get()
        {
            var cartas = _repository.Listar();
            return Ok(cartas);
        }
    }
}
