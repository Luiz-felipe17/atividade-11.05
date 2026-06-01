using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ativ_11._05.Models;
using Microsoft.AspNetCore.Mvc;

namespace ativ_11._05.Controllers
{
     [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : ControllerBase
    {
        private static List<Clientes> clientes = new List<Clientes>()
        {
            new Clientes { Id = 1, Nome = "Luan" },
            new Clientes { Id = 2, Nome = "matheus" },
            new Clientes { Id = 3, Nome = "pedro" },
            new Clientes { Id = 4, Nome = "Luiz" },
        };

        [HttpGet]
        public ActionResult<List<Clientes>> Get()
        {
            return Ok(clientes);
        }

        [HttpGet("{id}")]
        public ActionResult<Clientes> GetPorId(int id)
        {
            var cliente = clientes.FirstOrDefault(c => c.Id == id);

            if (cliente == null)
                return NotFound();

            return Ok(cliente);
        }

        [HttpPost("NovoCliente")]
        public ActionResult<Clientes> Cadastrar([FromBody]Clientes novoCliente)
        {
            novoCliente.Id = clientes.Max(p => p.Id) + 1;

            clientes.Add(novoCliente);

            return CreatedAtAction(
                nameof(GetPorId),
                new { id = novoCliente.Id },
                novoCliente);
        }
[HttpDelete("DeletarCliente")]
public IActionResult Deletar(int id, string nome)
{
    var cliente = clientes.FirstOrDefault(p => p.Id == id);

    if (cliente == null)
        return NotFound();

    clientes.Remove(cliente);

    return NoContent();
}  
    }
}