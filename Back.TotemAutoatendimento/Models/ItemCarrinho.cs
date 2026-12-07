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

        private Produto _produto;
        private int _quantidade;
        private decimal _subTotal;

        public Produto Produto { get => _produto; set => _produto = value; }
        public int Quantidade { get => _quantidade; set => _quantidade = value; }
        public decimal SubTotal { get => _produto.Preco * _quantidade; }

    }
}
