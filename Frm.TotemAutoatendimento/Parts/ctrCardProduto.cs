using Back.TotemAutoatendimento.Models;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Frm.TotemAutoatendimento.Parts
{
    public partial class ctrCardProduto : UserControl
    {
        // Armazena o tamanho e a posição original da imagem
        private Size tamanhoOriginalImagem;
        private Point posicaoOriginalImagem;


        // Dados exibidos no card
        private string _nomeProduto;
        private string _descricao;
        private decimal _preco;
        private Image _imagemProduto;


        // Configurações visuais
        private const int RaioCard = 20;
        private const int RaioImagem = 12;
        private const int ZoomImagem = 8;


        // Cores utilizadas no efeito hover
        private readonly Color corHover = Color.FromArgb(255, 244, 230);
        private readonly Color corTextoHover = Color.FromArgb(220, 38, 38);


        // Guarda as cores originais para restaurar após o hover
        private Color corNormal;
        private Color corTextoNormal;


        // Evita que o hover seja executado várias vezes
        private bool _emHover = false;


        // Quantidade selecionada para adicionar ao carrinho
        private int _quantidade = 1;

        public string NomeProduto
        {
            get => _nomeProduto;
            set
            {
                _nomeProduto = value;
                lblNome.Text = value;
            }
        }

        public string Descricao
        {
            get => _descricao;
            set
            {
                _descricao = value;
                lblDescricao.Text = value;
            }
        }

        public decimal Preco
        {
            get => _preco;
            set
            {
                _preco = value;
                lblPreco.Text = $"R$ {value:N2}";
            }
        }

        public Image ImagemProduto
        {
            get => _imagemProduto;
            set
            {
                _imagemProduto = value;
                picProduto.Image = value;
            }
        }

        // Retorna a quantidade escolhida pelo cliente
        public int Quantidade
        {
            get => _quantidade;
        }


        // Guarde o produto
        public Produto Produto { get; set; }


        public event EventHandler ProdutoAdicionado;




        // Configuração inicial do card
        public ctrCardProduto()
        {
            InitializeComponent();

            lblQuantidade.Text = "1";

            this.BackColor = Color.White;


            DoubleBuffered = true;
            ResizeRedraw = true;

            picProduto.SizeMode = PictureBoxSizeMode.Zoom;
            picProduto.BorderStyle = BorderStyle.None;
            picProduto.BackColor = Color.White;

            // Faz os labels acompanharem a cor do card
            foreach (Control c in Controls)
            {
                if (c is Label)
                    c.BackColor = Color.Transparent;
            }

            corNormal = BackColor;
            corTextoNormal = lblNome.ForeColor;

            tamanhoOriginalImagem = picProduto.Size;
            posicaoOriginalImagem = picProduto.Location;

            Resize += (s, e) => ArredondarCard();
            picProduto.Resize += (s, e) => ArredondarImagem();

            ArredondarCard();
            ArredondarImagem();

            AplicarHover(this);
        }

        // Aplica os eventos de hover ao card e seus controles internos
        private void AplicarHover(Control controle)
        {
            controle.MouseEnter += Card_MouseEnter;
            controle.MouseLeave += Card_MouseLeave;

            foreach (Control filho in controle.Controls)
                AplicarHover(filho);
        }

        // Destaca o card quando o mouse entra
        private void Card_MouseEnter(object sender, EventArgs e)
        {
            if (_emHover)
                return;

            _emHover = true;

            Cursor = Cursors.Hand;
            BackColor = corHover;
            lblNome.ForeColor = corTextoHover;

            picProduto.Size = new Size(
                tamanhoOriginalImagem.Width + ZoomImagem,
                tamanhoOriginalImagem.Height + ZoomImagem);

            picProduto.Location = new Point(
                posicaoOriginalImagem.X - ZoomImagem / 2,
                posicaoOriginalImagem.Y - ZoomImagem / 2);
        }

        // Retorna o card ao estado original
        private void Card_MouseLeave(object sender, EventArgs e)
        {
            Point posicao = PointToClient(Cursor.Position);

            if (ClientRectangle.Contains(posicao))
                return;

            _emHover = false;

            Cursor = Cursors.Default;
            BackColor = corNormal;
            lblNome.ForeColor = corTextoNormal;

            picProduto.Size = tamanhoOriginalImagem;
            picProduto.Location = posicaoOriginalImagem;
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

        // Atualiza o formato arredondado do card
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

        // Desenha a borda do card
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

        // Aumenta a quantidade selecionada
        private void btnMais_Click(object sender, EventArgs e)
        {
            _quantidade++;

            lblQuantidade.Text = _quantidade.ToString();
        }

        // Impede que a quantidade seja menor que 1
        private void btnMenos_Click(object sender, EventArgs e)
        {
            if (_quantidade > 1)
            {
                _quantidade--;

                lblQuantidade.Text = _quantidade.ToString();
            }
        }

        private void btnAdicionarProd_Click(object sender, EventArgs e)
        {
            ProdutoAdicionado?.Invoke(this, EventArgs.Empty);

            // volta a quantidade para 1 depois de adicionar
            _quantidade = 1;
            lblQuantidade.Text = "1";
        }
    }
}