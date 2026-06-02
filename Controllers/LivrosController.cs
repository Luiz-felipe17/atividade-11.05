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
    public class LivrosController : ControllerBase
    {
        private static List<Livro> livros = new List<Livro>()
        {
new Livro { Id = 1, Titulo = "O Poder do Hábito", Autor = "Charles Duhigg" },
new Livro { Id = 2, Titulo = "Hábitos Atômicos", Autor = "James Clear" },
new Livro { Id = 3, Titulo = "Pai Rico, Pai Pobre", Autor = "Robert T. Kiyosaki" },
new Livro { Id = 4, Titulo = "Quem Pensa Enriquece", Autor = "Napoleon Hill" },
new Livro { Id = 5, Titulo = "Como Fazer Amigos e Influenciar Pessoas", Autor = "Dale Carnegie" },
new Livro { Id = 6, Titulo = "O Milagre da Manhã", Autor = "Hal Elrod" },
new Livro { Id = 7, Titulo = "A Coragem de Ser Imperfeito", Autor = "Brené Brown" },
new Livro { Id = 8, Titulo = "Mindset", Autor = "Carol S. Dweck" },
new Livro { Id = 9, Titulo = "O Homem Mais Rico da Babilônia", Autor = "George S. Clason" },
new Livro { Id = 10, Titulo = "Essencialismo", Autor = "Greg McKeown" },
new Livro { Id = 11, Titulo = "Meditações", Autor = "Marco Aurélio" },
new Livro { Id = 12, Titulo = "A República", Autor = "Platão" },
new Livro { Id = 13, Titulo = "Assim Falou Zaratustra", Autor = "Friedrich Nietzsche" },
new Livro { Id = 14, Titulo = "Além do Bem e do Mal", Autor = "Friedrich Nietzsche" },
new Livro { Id = 15, Titulo = "O Príncipe", Autor = "Nicolau Maquiavel" },
new Livro { Id = 16, Titulo = "Discurso do Método", Autor = "René Descartes" },
new Livro { Id = 17, Titulo = "O Mundo de Sofia", Autor = "Jostein Gaarder" },
new Livro { Id = 18, Titulo = "A Arte da Guerra", Autor = "Sun Tzu" },
new Livro { Id = 19, Titulo = "O Mito de Sísifo", Autor = "Albert Camus" },
new Livro { Id = 20, Titulo = "Cartas de um Estoico", Autor = "Sêneca" }
        };

          [HttpGet]
    public IActionResult Listar()
    {
        return Ok(livros);
    }

    [HttpPost]
    public IActionResult Cadastrar(Livro livro)
    {
        livros.Add(livro);
        return Ok(livro);
    }

    [HttpPut]
    public IActionResult Atualizar(int id, string titulo, string autor)
    {
        var livro = livros.FirstOrDefault(l => l.Id == id);

        if (livro == null)
        {
            return NotFound();
        }

        livro.Titulo = titulo;
        livro.Autor = autor;

        return Ok(livro);
    }

    [HttpDelete]
    public IActionResult Excluir(int id)
    {
        var livro = livros.FirstOrDefault(l => l.Id == id);

        if (livro == null)
        {
            return NotFound();
        }

        livros.Remove(livro);

        return Ok();
    }
    }

}