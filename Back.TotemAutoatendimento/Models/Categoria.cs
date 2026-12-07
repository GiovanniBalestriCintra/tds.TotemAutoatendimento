using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Back.TotemAutoatendimento.Models
{
    public class Categoria
    {
        private int _idCategoria;
        private string _nome;

        public int IdCategoria
        {
            get => _idCategoria;
            set => _idCategoria = value;
        }

        public string Nome
        {
            get => _nome;
            set => _nome = value;
        }
    }
}
