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

namespace Frm.TotemAutoatendimento.Parts
{
    public partial class ctrCardProduto : UserControl
    {
        private Size tamanhoOriginalImagem;
        private Point posicaoOriginalImagem;

        private string _nomeProduto;
        private string _descricao;
        private decimal _preco;
        private Image _imagemProduto;

        private const int RaioCard = 20;
        private const int RaioImagem = 12;
        private const int ZoomImagem = 8; // quanto a foto cresce no hover (em px)

        // Cores do hover
        private readonly Color corHover = Color.FromArgb(255, 244, 230);
        private readonly Color corTextoHover = Color.FromArgb(220, 38, 38);
        private Color corNormal;
        private Color corTextoNormal;
        private bool _emHover = false;

        public string NomeProduto
        {
            get => _nomeProduto;
            set { _nomeProduto = value; lblNome.Text = value; }
        }

        public string Descricao
        {
            get => _descricao;
            set { _descricao = value; lblDescricao.Text = value; }
        }

        public decimal Preco
        {
            get => _preco;
            set { _preco = value; lblPreco.Text = $"R$ {value:N2}"; }
        }

        public Image ImagemProduto
        {
            get => _imagemProduto;
            set { _imagemProduto = value; picProduto.Image = value; }
        }

        public ctrCardProduto()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
            this.ResizeRedraw = true;

            picProduto.SizeMode = PictureBoxSizeMode.Zoom;
            picProduto.BorderStyle = BorderStyle.None; // None, pois a borda seria cortada nos cantos
            picProduto.BackColor = Color.White;

            // Lbls transparentes para acompanhar a cor de fundo do card
            foreach (Control c in this.Controls)
            {
                if (c is Label)
                    c.BackColor = Color.Transparent;
            }

            // guarda os valores originais para voltar no MouseLeave
            corNormal = this.BackColor;
            corTextoNormal = lblNome.ForeColor;
            tamanhoOriginalImagem = picProduto.Size;
            posicaoOriginalImagem = picProduto.Location;

            this.Resize += (s, e) => ArredondarCard();
            picProduto.Resize += (s, e) => ArredondarImagem();

            ArredondarCard();
            ArredondarImagem();

            AplicarHover(this);
        }

        // Liga o hover no card e em todos os controles dentro dele
        private void AplicarHover(Control controle)
        {
            controle.MouseEnter += Card_MouseEnter;
            controle.MouseLeave += Card_MouseLeave;

            foreach (Control filho in controle.Controls)
                AplicarHover(filho);
        }

        private void Card_MouseEnter(object sender, EventArgs e)
        {
            if (_emHover) return; // já está em hover (mouse passou de um filho para outro)
            _emHover = true;

            Cursor = Cursors.Hand;
            this.BackColor = corHover;
            lblNome.ForeColor = corTextoHover;

            // Foto cresce a partir do centro, sem invadir os textos
            picProduto.Size = new Size(
                tamanhoOriginalImagem.Width + ZoomImagem,
                tamanhoOriginalImagem.Height + ZoomImagem);
            picProduto.Location = new Point(
                posicaoOriginalImagem.X - ZoomImagem / 2,
                posicaoOriginalImagem.Y - ZoomImagem / 2);
        }

        private void Card_MouseLeave(object sender, EventArgs e)
        {
            // Se o mouse ainda está dentro do card (passou para um filho), não faz nada
            Point posicao = this.PointToClient(Cursor.Position);
            if (this.ClientRectangle.Contains(posicao))
                return;

            _emHover = false;

            Cursor = Cursors.Default;
            this.BackColor = corNormal;
            lblNome.ForeColor = corTextoNormal;

            picProduto.Size = tamanhoOriginalImagem;
            picProduto.Location = posicaoOriginalImagem;
        }

        private GraphicsPath CriarCaminhoArredondado(Rectangle r, int raio)
        {
            int d = raio * 2;
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void ArredondarCard()
        {
            if (Width <= 0 || Height <= 0) return;

            using (var caminho = CriarCaminhoArredondado(new Rectangle(0, 0, Width, Height), RaioCard))
            {
                this.Region?.Dispose();
                this.Region = new Region(caminho);
            }
        }

        private void ArredondarImagem()
        {
            if (picProduto.Width <= 0 || picProduto.Height <= 0) return;

            using (var caminho = CriarCaminhoArredondado(
                new Rectangle(0, 0, picProduto.Width, picProduto.Height), RaioImagem))
            {
                picProduto.Region?.Dispose();
                picProduto.Region = new Region(caminho);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (var caminho = CriarCaminhoArredondado(new Rectangle(0, 0, Width - 1, Height - 1), RaioCard))
            using (var pen = new Pen(Color.FromArgb(200, 200, 200), 1))
            {
                e.Graphics.DrawPath(pen, caminho);
            }
        }
    }
}