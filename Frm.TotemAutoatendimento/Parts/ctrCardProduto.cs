using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Frm.TotemAutoatendimento.Parts
{
    public partial class ctrCardProduto : UserControl
    {

        private string _nomeProduto;
        private string _descricao;
        private decimal _preco;
        private Image _imagemProduto;

        public string NomeProduto { get => _nomeProduto; set { _nomeProduto = value; lblNome.Text = value; } }

        public string Descricao { get => _descricao; set { _descricao = value; lblDescricao.Text = value; } }

        public decimal Preco { get => _preco; set { _preco = value; lblPreco.Text = $"R$ {value:N2}"; } }

        public Image ImagemProduto { get => _imagemProduto; set { _imagemProduto = value; picProduto.Image = value; } }

        public ctrCardProduto()
        {
            InitializeComponent();

            picProduto.SizeMode = PictureBoxSizeMode.Zoom;

            picProduto.BorderStyle = BorderStyle.FixedSingle;
            picProduto.BackColor = Color.White;
        }

    }
}
