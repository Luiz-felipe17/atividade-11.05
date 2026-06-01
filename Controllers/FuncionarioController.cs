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
    public class FuncionarioController : ControllerBase
    {
        private static List<Funcionario> funcionarios = new List<Funcionario>()
        {
            new Funcionario { Id = 1, Nome = "Carlos", Cargo = "Gerente", Salario = 5000 },
            new Funcionario { Id = 2, Nome = "Ana", Cargo = "Analista", Salario = 3500 }
        };

        
        [HttpGet("{id}")]
        public ActionResult<Funcionario> GetFuncionarioPorId(int id)
        {
            var funcionario = funcionarios.FirstOrDefault(f => f.Id == id);

            if (funcionario == null)
            {
                return NotFound();
            }

            return Ok(funcionario);
        }

        [HttpPost("NovoFuncionario")]
        public ActionResult<Funcionario> CadastrarFuncionario(Funcionario novoFuncionario)
        {
            novoFuncionario.Id = funcionarios.Count > 0
                ? funcionarios.Max(f => f.Id) + 1: 1;

            funcionarios.Add(novoFuncionario);

            return CreatedAtAction(
                nameof(GetFuncionarioPorId),
                new { id = novoFuncionario.Id },
                novoFuncionario);
        }

}
}