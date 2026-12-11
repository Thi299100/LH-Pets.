using Microsoft.AspNetCore.Mvc;
using LHPets.Models;
using LHPets.Data;

namespace LHPets.Controllers
{
    [ApiController]
    [Route("api/pets")]
    public class PetsController : ControllerBase
    {
        // GET: api/pets
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(DadosEmMemoria.Pets);
        }

        // POST: api/pets
        [HttpPost]
        public IActionResult Post(Pet pet)
        {
            // Verifica se o cliente existe
            var clienteExiste = DadosEmMemoria.Clientes
                .Any(c => c.Id == pet.ClienteId);

            if (!clienteExiste)
            {
                return BadRequest("Cliente não encontrado.");
            }

            // Gera o ID automaticamente
            pet.Id = DadosEmMemoria.Pets.Count == 0
                ? 1
                : DadosEmMemoria.Pets.Max(p => p.Id) + 1;

            DadosEmMemoria.Pets.Add(pet);

            return StatusCode(201, pet);
        }

        // GET: api/pets/cliente/{clienteId}
        [HttpGet("cliente/{clienteId}")]
        public IActionResult GetPorCliente(int clienteId)
        {
            var pets = DadosEmMemoria.Pets
                .Where(p => p.ClienteId == clienteId)
                .ToList();

            return Ok(pets);
        }
    }
}