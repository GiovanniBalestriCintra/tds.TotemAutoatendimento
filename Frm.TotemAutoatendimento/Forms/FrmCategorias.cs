using Frm.TotemAutoatendimento.Parts;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Frm.TotemAutoatendimento.Forms
{
    public partial class frmCategorias : Form
    {
        public frmCategorias()
        {
            InitializeComponent();
        }

        private void frmCategorias_Load(object sender, EventArgs e)
        {
            AdicionarCategorias();
        }



        private void AdicionarCategorias()
        {
            ctrCategoria lanche = new ctrCategoria();
            lanche.NomeCategoria = "Lanches";
            lanche.ImagemCategoria = Properties.Resources.catBurguer;

            ctrCategoria acompanhamento = new ctrCategoria();
            acompanhamento.NomeCategoria = "Acompanhamentos";
            acompanhamento.ImagemCategoria = Properties.Resources.catBatata;

            ctrCategoria bebida = new ctrCategoria();
            bebida.NomeCategoria = "Bebidas";
            bebida.ImagemCategoria = Properties.Resources.catBebida;

            ctrCategoria sobremesa = new ctrCategoria();
            sobremesa.NomeCategoria = "Sobremesas";
            sobremesa.ImagemCategoria = Properties.Resources.catSobremesa;

            flpCategorias.Controls.Add(lanche);
            flpCategorias.Controls.Add(acompanhamento);
            flpCategorias.Controls.Add(bebida);
            flpCategorias.Controls.Add(sobremesa);
        }

    }
}
