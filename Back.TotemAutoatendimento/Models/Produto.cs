using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Back.TotemAutoatendimento.Models
{
    public class Produto
    {

        // Variáveis

        private int _id;
        private string _nome;
        private string _descricao;
        private decimal _preco;
        private int _categoriaId;
        private string _imagem;

        public int Id { get => _id; set => _id = value; }
        public string Nome { get => _nome; set => _nome = value; }
        public string Descricao { get => _descricao; set => _descricao = value; }
        public decimal Preco { get => _preco; set => _preco = value; }
        public int CategoriaId { get => _categoriaId; set => _categoriaId = value; }
        public string Imagem { get => _imagem; set => _imagem = value; }
    }
}
