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
public class FilmeController : ControllerBase
{
    private static List<Filme> filmes = new List<Filme>()
    {
        new Filme { Id = 1, Titulo = "Interestelar", Genero = "Ficção", Ano = 2014 },
        new Filme { Id = 2, Titulo = "Matrix", Genero = "Ação", Ano = 1999 }
    };

    [HttpGet]
    public IActionResult Listar()
    {
        return Ok(filmes);
    }

    [HttpPost]
    public IActionResult Cadastrar ([FromBody] Filme filme)
    {
        filme.Id = filmes.Count > 0 ? filmes.Max(f => f.Id) + 1 : 1;
        filmes.Add(filme);

        return CreatedAtAction(nameof(Listar), new { id = filme.Id }, filme);
    }

    [HttpPut("{id}")]
    public IActionResult Editar(int id, [FromBody] Filme filmeAtualizado)
    {
        var filme = filmes.FirstOrDefault(f => f.Id == id);

        if (filme == null)
        {
            return NotFound();
        }

        filme.Titulo = filmeAtualizado.Titulo;
        filme.Genero = filmeAtualizado.Genero;
        filme.Ano = filmeAtualizado.Ano;

        return NoContent();
    }
    [HttpDelete("DeletarFilme")]
public IActionResult Deletar(int id)
{
    var filme = filmes.FirstOrDefault(p => p.Id == id);

    if (filme == null)
        return NotFound();

    filmes.Remove(filme);

    return NoContent();
}
}
}