using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Frm.TotemAutoatendimento.Forms
{
    public partial class FrmTelaInicial : Form
    {
        public FrmTelaInicial()
        {
            InitializeComponent();
        }

        private void FormTelaInicial_Load(object sender, EventArgs e)
        {



        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            frmCategorias frm = new frmCategorias();

            frm.Show();

            this.Hide();
        }
    }
}
