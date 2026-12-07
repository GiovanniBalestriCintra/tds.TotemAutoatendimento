using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Back.TotemAutoatendimento.Models
{
    public class Produto
    {
        private int _idProduto;
        private string _nome;
        private string _descricao;
        private decimal _preco;
        private string _imagem;
        private int _idCategoria;

        public int IdProduto
        {
            get => _idProduto;
            set => _idProduto = value;
        }

        public string Nome
        {
            get => _nome;
            set => _nome = value;
        }

        public string Descricao
        {
            get => _descricao;
            set => _descricao = value;
        }

        public decimal Preco
        {
            get => _preco;
            set => _preco = value;
        }

        public string Imagem
        {
            get => _imagem;
            set => _imagem = value;
        }

        public int IdCategoria
        {
            get => _idCategoria;
            set => _idCategoria = value;
        }
    }
}
