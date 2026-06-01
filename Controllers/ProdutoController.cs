using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ativ_11._05.Models;
using Microsoft.AspNetCore.Mvc;
using static ativ_11._05.Models.Produto;

namespace ativ_11._05.Controllers
{
   [ApiController]
    [Route("api/[controller]")]
    public class ProdutoController : ControllerBase
    {
        private static List<Produto> produtos = new List<Produto>()
        {
            new Produto { Id = 1, Nome = "Notebook", Preco = 3550, Estoque = 120 },
            new Produto { Id = 2, Nome = "Mouse", Preco = 90, Estoque = 200},
            new Produto { Id = 3, Nome = "sanduiche", Preco = 5, Estoque = 5},
            new Produto { Id = 4, Nome =  "placa de video", Preco = 1450, Estoque = 25},

        };

        [HttpGet]
public ActionResult<List<Produto>> Get()
{
    return Ok(produtos);
}

[HttpGet("{id}")]
public ActionResult<Produto> GetPorId(int id)
{
    var produto = produtos.FirstOrDefault(p => p.Id == id);

    if (produto == null)
    {
        return NotFound();
    }

    return Ok(produto);
}

    
[HttpGet("PrecoMaiorQue100")]

public ActionResult<IEnumerable<Produto>> GetProdutosCaros()
{
    var produtosCaros = produtos.Where(p => p.Preco > 100).ToList();

    return Ok(produtosCaros);
}

[HttpGet("NomeDoProdutos/{nome}")]
public IActionResult NomeDoProdutos(string nome)
{
    var produto = produtos.Where(p => p.Nome.Contains(nome));
            if(produto== null)
            {
                return NotFound();
            }
            return Ok(produto);
}

 [HttpPost("NovoProduto{id}")]
   public ActionResult<Produto> Criar(Produto novoProduto)
    {
        novoProduto.Id = produtos.Count > 0 ? produtos.Max(p => p.Id) + 1: 1;

        produtos.Add(novoProduto);

        return CreatedAtAction(
            nameof(GetPorId),
            new { id = novoProduto.Id },
            novoProduto);
     }

 [HttpPut("Alterar/{id}")]
   public IActionResult Alterar(int id, string nome)
    {
    var produto = produtos.FirstOrDefault(p => p.Id == id);
            if(produto == null)
            {
                return NotFound();
            } 
            produto.Nome = nome;
            return Ok(produto);
    }
     [HttpPut("QuantidadeEstoque")]
   public IActionResult Quantidade(int id, int estoque)
    {
    var produto = produtos.FirstOrDefault(p => p.Id == id);
            if(produto == null)
            {
                return NotFound();
            } 
            produto.Estoque = estoque;
            return Ok(produto);
    }


[HttpDelete("DeletarProduto")]
public IActionResult Deletar(int id)
{
    var produto = produtos.FirstOrDefault(p => p.Id == id);

    if (produto == null)
        return NotFound();

    produtos.Remove(produto);

    return NoContent();
}
[HttpDelete("{id}")]
public IActionResult Delete(int id)
{
    var produto = produtos.FirstOrDefault(p => p.Id == id);

    if (produto == null)
    {
        return NotFound();
    }

    produtos.Remove(produto);

    return NoContent();
}    
[HttpDelete("apagar-todos")]
    public IActionResult ApagarTodos()
    {
        produtos.Clear(); 

        return NoContent(); 
    }   
    }
}