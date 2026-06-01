using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ativ_11._05.Models
{
    public class Produto
    {
        public int Id { get;  set; }
        public string Nome { get; set; } = string.Empty;
        public int Preco { get; set; }
        public int Estoque { get; set; }
    }
}