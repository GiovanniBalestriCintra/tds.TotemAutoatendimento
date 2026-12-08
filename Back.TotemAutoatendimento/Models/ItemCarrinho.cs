using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Back.TotemAutoatendimento.Models;

namespace Back.TotemAutoatendimento.Models
{
    public class ItemCarrinho
    {
        // Produto associado ao item do carrinho
        private Produto _produto;

        // Quantidade escolhida pelo cliente
        private int _quantidade;

        public Produto Produto { get => _produto; set => _produto = value; }
        public int Quantidade { get => _quantidade; set => _quantidade = value; }

        // Calcula o valor total desse item
        public decimal SubTotal { get => _produto.Preco * _quantidade; }

    }
}
