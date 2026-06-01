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
    public class LivroController : ControllerBase
    {
        private static List<Livros> livros = new List<Livros>()
        {
            new Livros { Id = 1, Titulo = "Dom Casmurro", Autor = "Machado de Assis" },
            new Livros { Id = 2, Titulo = "O Hobbit", Autor = "J.R.R. Tolkien" }
        };

        [HttpPost]
        public ActionResult<Livros> AdicionarLivro(Livros novoLivro)
        {
            novoLivro.Id = livros.Count > 0
                ? livros.Max(l => l.Id) + 1
                : 1;

            livros.Add(novoLivro);

            return CreatedAtAction(
                nameof(GetLivroPorId),
                new { id = novoLivro.Id },
                novoLivro
            );
        }

        [HttpGet("{id}")]
        public ActionResult<Livros> GetLivroPorId(int id)
        {
            var livro = livros.FirstOrDefault(l => l.Id == id);

            if (livro == null)
            {
                return NotFound();
            }

            return Ok(livro);
        }
    }
}