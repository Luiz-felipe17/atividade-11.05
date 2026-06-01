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
    public class AlunosController : ControllerBase
    {
        private static List<Alunos> alunos = new List<Alunos>()
        {
            new Alunos { Id = 1, Nome = "Luan", Nota = 10 },
            new Alunos { Id = 2, Nome = "Pedro", Nota = 7 },
            new Alunos { Id = 3, Nome = "Luiz", Nota = 5 },
            new Alunos { Id = 4, Nome = "Matheus", Nota = 9 }
        };
[HttpGet]
public ActionResult<List<Alunos>> Get()
{
    return Ok(alunos);
}

[HttpGet("{id}")]
public ActionResult<Alunos> GetPorId(int id)
{
    var aluno = alunos.FirstOrDefault(p => p.Id == id);

    if (alunos == null)
    {
        return NotFound();
    }

    return Ok(alunos);
}

        [HttpPost("NovoAluno")]
        public ActionResult<Alunos> Cadastrar([FromBody]Alunos novoAlunos)
        {
            novoAlunos.Id = alunos.Max(p => p.Id) + 1;

            alunos.Add( novoAlunos);

            return CreatedAtAction(
                nameof(GetPorId),
                new { id =  novoAlunos.Id },
                 novoAlunos);
        }

[HttpPut("atualizarDados")]
public IActionResult Alterar(int id,string nome ,decimal nota)
 {
    var aluno = alunos.FirstOrDefault(p => p.Id == id);

    if (aluno == null)
    {
        return NotFound();
    }

    aluno.Nome = nome;
    aluno.Nota = nota;

    return NoContent();
 }
 [HttpDelete("DeletarAluno")]
public IActionResult Deletar(int id)
{
    var aluno = alunos.FirstOrDefault(p => p.Id == id);

    if (aluno == null)
        return NotFound();

    alunos.Remove(aluno);

    return NoContent();
} 

}
}