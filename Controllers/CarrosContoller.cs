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
    public class CarrosController : ControllerBase
    {
          private static List<Carro> carros = new List<Carro>()
        {
    new Carro { Id = 1, Marca = "Bugatti", Modelo = "Chiron Super Sport" },
    new Carro { Id = 2, Marca = "Koenigsegg", Modelo = "Jesko Absolut" },
    new Carro { Id = 3, Marca = "Pagani", Modelo = "Huayra R" },
    new Carro { Id = 4, Marca = "McLaren", Modelo = "P1" },
    new Carro { Id = 5, Marca = "Ferrari", Modelo = "LaFerrari" },
    new Carro { Id = 6, Marca = "Porsche", Modelo = "918 Spyder" },
    new Carro { Id = 7, Marca = "Toyota", Modelo = "GR Yaris Rally1" },
    new Carro { Id = 8, Marca = "Hyundai", Modelo = "i20 N Rally1" },
    new Carro { Id = 9, Marca = "Ford", Modelo = "Puma Rally1" },
    new Carro { Id = 10, Marca = "Audi", Modelo = "Sport Quattro S1" }
        };

[HttpGet]
public IActionResult Listar()
{
    return Ok(carros);
}

[HttpPost]
public IActionResult Cadastrar(Carro carro)
{
    carros.Add(carro);
    return Ok(carro);
}

[HttpPut]
public IActionResult Atualizar(int id, string marca, string modelo)
{
    var carro = carros.FirstOrDefault(c => c.Id == id);

    if (carro == null)
    {
        return NotFound();
    }

    carro.Marca = marca;
    carro.Modelo = modelo;

    return Ok(carro);
}

[HttpDelete]
public IActionResult Excluir(int id)
{
    var carro = carros.FirstOrDefault(c => c.Id == id);

    if (carro == null)
    {
        return NotFound();
    }

    carros.Remove(carro);

    return Ok();
}
    }
}