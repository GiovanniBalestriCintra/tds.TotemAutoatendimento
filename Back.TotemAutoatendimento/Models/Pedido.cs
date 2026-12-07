using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Back.TotemAutoatendimento.Models
{
    public class Pedido
    {

        private int _id;
        private DateTime _dataPedido;
        private List<ItemCarrinho> _itens;

        public int Id { get => _id; set => _id = value; }

        public DateTime DataPedido { get => _dataPedido; set => _dataPedido = value; }

        public List<ItemCarrinho> Itens { get => _itens; set => _itens = value; }

        public decimal ValorTotal { get => _itens.Sum(i => i.SubTotal); }

        public Pedido()
        {
            _itens = new List<ItemCarrinho>();
        }

    }
}
