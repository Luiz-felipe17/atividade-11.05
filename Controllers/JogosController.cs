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
    public class JogosController :ControllerBase
    {
        private static List<Jogo> jogos = new List<Jogo>()
{
    new Jogo { Id = 1, Nome = "Forza Horizon 5", Genero = "Corrida" },
    new Jogo { Id = 2, Nome = "Gran Turismo 7", Genero = "Simulação" },
    new Jogo { Id = 3, Nome = "EA Sports WRC", Genero = "Rali" },
    new Jogo { Id = 4, Nome = "Dirt Rally 2.0", Genero = "Rali" },
    new Jogo { Id = 5, Nome = "Assetto Corsa", Genero = "Simulação" },
    new Jogo { Id = 6, Nome = "Need for Speed Heat", Genero = "Corrida" },
    new Jogo { Id = 7, Nome = "BeamNG.drive", Genero = "Simulação" },
    new Jogo { Id = 8, Nome = "The Crew Motorfest", Genero = "Corrida" },
    new Jogo { Id = 9, Nome = "Richard Burns Rally", Genero = "Rali" },
    new Jogo { Id = 10, Nome = "Project CARS 2", Genero = "Simulação" }
};
       [HttpGet]
public IActionResult Listar()
{
    return Ok(jogos);
}

[HttpPost]
public IActionResult Cadastrar(Jogo jogo)
{
    jogos.Add(jogo);
    return Ok(jogo);
}

[HttpPut]
public IActionResult Atualizar(int id, string nome, string genero)
{
    var jogo = jogos.FirstOrDefault(j => j.Id == id);

    if (jogo == null)
    {
        return NotFound();
    }

    jogo.Nome = nome;
    jogo.Genero = genero;

    return Ok(jogo);
}

[HttpDelete]
public IActionResult Excluir(int id)
{
    var jogo = jogos.FirstOrDefault(j => j.Id == id);

    if (jogo == null)
    {
        return NotFound();
    }

    jogos.Remove(jogo);

    return Ok();
} 
    }
}