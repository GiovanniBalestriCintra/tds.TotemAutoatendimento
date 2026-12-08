using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace Frm.TotemAutoatendimento.Parts
{
    public partial class ctrCategoria : UserControl
    {

        private Size tamanhoOriginal;
        private Size tamanhoOriginalImagem;


        private string _nomeCategoria;
        private Image _imagemCategoria;

        private int _idCategoria;

        public int IdCategoria
        {
            get => _idCategoria;
            set => _idCategoria = value;
        }


        public string NomeCategoria
        {
            get => _nomeCategoria;
            set
            {
                _nomeCategoria = value;
                lblCategoria.Text = value;
            }
        }

        public Image ImagemCategoria
        {
            get => _imagemCategoria;
            set
            {
                _imagemCategoria = value;
                picCategoria.Image = value;
            }
        }



        public ctrCategoria()
        {
            InitializeComponent();

            this.BackColor = Color.White;

            ArredondarBordas();

            tamanhoOriginal = this.Size;
            tamanhoOriginalImagem = picCategoria.Size;

            this.MouseEnter += ctrCategoria_MouseEnter;
            this.MouseLeave += ctrCategoria_MouseLeave;

            lblCategoria.MouseEnter += ctrCategoria_MouseEnter;
            lblCategoria.MouseLeave += ctrCategoria_MouseLeave;

            picCategoria.MouseEnter += ctrCategoria_MouseEnter;
            picCategoria.MouseLeave += ctrCategoria_MouseLeave;

            // Eventos de clique
            this.Click += ctrCategoria_Click;

            lblCategoria.Click += ctrCategoria_Click;

            picCategoria.Click += ctrCategoria_Click;
        }


        private void ctrCategoria_MouseEnter(object? sender, EventArgs e)
        {
            Cursor = Cursors.Hand;

            this.BackColor = Color.FromArgb(255, 244, 230);

            picCategoria.Size = new Size(
                tamanhoOriginalImagem.Width + 10,
                tamanhoOriginalImagem.Height + 10);

            lblCategoria.ForeColor = Color.FromArgb(220, 38, 38);
        }

        private void ctrCategoria_MouseLeave(object? sender, EventArgs e)
        {
            this.BackColor = Color.White;

            picCategoria.Size = tamanhoOriginalImagem;

            lblCategoria.ForeColor = Color.FromArgb(30, 41, 59);
        }



        private void ArredondarBordas()
        {
            GraphicsPath path = new GraphicsPath();

            int raio = 20;

            path.AddArc(0, 0, raio, raio, 180, 90);
            path.AddArc(this.Width - raio, 0, raio, raio, 270, 90);
            path.AddArc(this.Width - raio, this.Height - raio, raio, raio, 0, 90);
            path.AddArc(0, this.Height - raio, raio, raio, 90, 90);

            path.CloseFigure();

            this.Region = new Region(path);
        }


        // Evento disparado quando uma categoria é clicada
        public event EventHandler CategoriaSelecionada;

        private void ctrCategoria_Click(object? sender, EventArgs e)
        {
            CategoriaSelecionada?.Invoke(this, EventArgs.Empty);
        }

    }
}
