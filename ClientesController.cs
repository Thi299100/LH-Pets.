using Microsoft.AspNetCore.Mvc;
using LHPets.Models;
using LHPets.Data;

namespace LHPets.Controllers
{
    [ApiController]
    [Route("api/clientes")]
    public class ClientesController : ControllerBase
    {
        // GET: api/clientes
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(DadosEmMemoria.Clientes);
        }

        // POST: api/clientes
        [HttpPost]
        public IActionResult Post(Cliente cliente)
        {
            cliente.Id = DadosEmMemoria.Clientes.Count == 0
                ? 1
                : DadosEmMemoria.Clientes.Max(c => c.Id) + 1;

            DadosEmMemoria.Clientes.Add(cliente);

            return StatusCode(201, cliente);
        }
    }
}