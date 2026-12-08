using Back.TotemAutoatendimento.Models;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace Frm.TotemAutoatendimento.Parts
{
    public partial class ctrItensCarrinho : UserControl
    {
        // Configurações visuais
        private const int RaioCard = 15;
        private const int RaioImagem = 10;

        // Eventos que o FrmPrincipal escuta para atualizar o carrinho
        public event EventHandler Aumentar;
        public event EventHandler Diminuir;
        public event EventHandler Remover;

        public ctrItensCarrinho()
        {
            InitializeComponent();

            this.BackColor = Color.White;

            DoubleBuffered = true;
            ResizeRedraw = true;

            // Liga os botões aos eventos (não precisa dar dois cliques no Designer)
            btnMais.Click += (s, e) => Aumentar?.Invoke(this, EventArgs.Empty);
            btnMenos.Click += (s, e) => Diminuir?.Invoke(this, EventArgs.Empty);
            btnExcluir.Click += (s, e) => Remover?.Invoke(this, EventArgs.Empty);

            picProduto.SizeMode = PictureBoxSizeMode.Zoom;

            // Refaz o arredondamento quando o tamanho mudar
            Resize += (s, e) => ArredondarCard();
            picProduto.Resize += (s, e) => ArredondarImagem();

            ArredondarCard();
            ArredondarImagem();
        }

        // Preenche o controle com os dados do item do carrinho
        public void Preencher(ItemCarrinho item)
        {
            lblNomeProduto.Text = item.Produto.Nome;
            lblQuantidade.Text = $"{item.Quantidade}x";
            lblPreco.Text = $"R$ {item.SubTotal:N2}";

            // Carrega a imagem se o produto tiver o caminho salvo
            if (!string.IsNullOrEmpty(item.Produto.Imagem))
            {
                string caminho = Path.Combine(
                    Application.StartupPath,
                    item.Produto.Imagem);

                if (File.Exists(caminho))
                    picProduto.Image = Image.FromFile(caminho);
            }
        }

        // Cria um caminho com cantos arredondados
        private GraphicsPath CriarCaminhoArredondado(Rectangle r, int raio)
        {
            int d = raio * 2;

            GraphicsPath path = new GraphicsPath();

            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);

            path.CloseFigure();

            return path;
        }

        // Atualiza o formato arredondado do controle
        private void ArredondarCard()
        {
            if (Width <= 0 || Height <= 0)
                return;

            using (var caminho = CriarCaminhoArredondado(
                new Rectangle(0, 0, Width, Height), RaioCard))
            {
                Region?.Dispose();
                Region = new Region(caminho);
            }
        }

        // Atualiza o formato arredondado da imagem
        private void ArredondarImagem()
        {
            if (picProduto.Width <= 0 || picProduto.Height <= 0)
                return;

            using (var caminho = CriarCaminhoArredondado(
                new Rectangle(0, 0, picProduto.Width, picProduto.Height), RaioImagem))
            {
                picProduto.Region?.Dispose();
                picProduto.Region = new Region(caminho);
            }
        }

        // Desenha a borda do controle
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (var caminho = CriarCaminhoArredondado(
                new Rectangle(0, 0, Width - 1, Height - 1), RaioCard))
            using (var pen = new Pen(Color.FromArgb(200, 200, 200), 1))
            {
                e.Graphics.DrawPath(pen, caminho);
            }
        }
    }
}