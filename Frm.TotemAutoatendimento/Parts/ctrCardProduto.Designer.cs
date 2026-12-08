namespace Frm.TotemAutoatendimento.Parts
{
    partial class ctrCardProduto
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            picProduto = new ReaLTaiizor.Controls.HopePictureBox();
            lblNome = new ReaLTaiizor.Controls.HeaderLabel();
            lblDescricao = new ReaLTaiizor.Controls.HeaderLabel();
            lblPreco = new ReaLTaiizor.Controls.HeaderLabel();
            btnMais = new ReaLTaiizor.Controls.HopeRoundButton();
            btnAdicionarProd = new ReaLTaiizor.Controls.HopeRoundButton();
            lblQuantidade = new ReaLTaiizor.Controls.HeaderLabel();
            btnMenos = new ReaLTaiizor.Controls.HopeRoundButton();
            ((System.ComponentModel.ISupportInitialize)picProduto).BeginInit();
            SuspendLayout();
            // 
            // picProduto
            // 
            picProduto.BackColor = Color.Transparent;
            picProduto.Location = new Point(3, 6);
            picProduto.Name = "picProduto";
            picProduto.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            picProduto.Size = new Size(180, 180);
            picProduto.SizeMode = PictureBoxSizeMode.CenterImage;
            picProduto.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            picProduto.TabIndex = 0;
            picProduto.TabStop = false;
            picProduto.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            // 
            // lblNome
            // 
            lblNome.BackColor = Color.Transparent;
            lblNome.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNome.ForeColor = Color.FromArgb(64, 64, 64);
            lblNome.Location = new Point(196, 3);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(229, 33);
            lblNome.TabIndex = 1;
            lblNome.Text = "Nome";
            lblNome.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDescricao
            // 
            lblDescricao.BackColor = Color.Transparent;
            lblDescricao.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescricao.ForeColor = Color.FromArgb(64, 64, 64);
            lblDescricao.Location = new Point(196, 45);
            lblDescricao.Name = "lblDescricao";
            lblDescricao.Size = new Size(211, 57);
            lblDescricao.TabIndex = 1;
            lblDescricao.Text = "Descricao";
            // 
            // lblPreco
            // 
            lblPreco.BackColor = Color.Transparent;
            lblPreco.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPreco.ForeColor = Color.ForestGreen;
            lblPreco.Location = new Point(196, 102);
            lblPreco.Name = "lblPreco";
            lblPreco.Size = new Size(229, 44);
            lblPreco.TabIndex = 1;
            lblPreco.Text = "Preco";
            lblPreco.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnMais
            // 
            btnMais.BorderColor = Color.FromArgb(220, 223, 230);
            btnMais.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnMais.DangerColor = Color.FromArgb(245, 108, 108);
            btnMais.DefaultColor = Color.FromArgb(255, 255, 255);
            btnMais.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMais.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnMais.InfoColor = Color.FromArgb(144, 147, 153);
            btnMais.Location = new Point(281, 158);
            btnMais.Name = "btnMais";
            btnMais.PrimaryColor = Color.FromArgb(192, 0, 0);
            btnMais.Size = new Size(28, 28);
            btnMais.SuccessColor = Color.FromArgb(103, 194, 58);
            btnMais.TabIndex = 2;
            btnMais.Text = "+";
            btnMais.TextColor = Color.White;
            btnMais.WarningColor = Color.FromArgb(230, 162, 60);
            btnMais.Click += btnMais_Click;
            // 
            // btnAdicionarProd
            // 
            btnAdicionarProd.BorderColor = Color.FromArgb(220, 223, 230);
            btnAdicionarProd.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnAdicionarProd.DangerColor = Color.FromArgb(245, 108, 108);
            btnAdicionarProd.DefaultColor = Color.FromArgb(255, 255, 255);
            btnAdicionarProd.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAdicionarProd.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnAdicionarProd.InfoColor = Color.FromArgb(144, 147, 153);
            btnAdicionarProd.Location = new Point(340, 158);
            btnAdicionarProd.Name = "btnAdicionarProd";
            btnAdicionarProd.PrimaryColor = Color.FromArgb(192, 0, 0);
            btnAdicionarProd.Size = new Size(104, 28);
            btnAdicionarProd.SuccessColor = Color.FromArgb(103, 194, 58);
            btnAdicionarProd.TabIndex = 2;
            btnAdicionarProd.Text = "Adicionar";
            btnAdicionarProd.TextColor = Color.White;
            btnAdicionarProd.WarningColor = Color.FromArgb(230, 162, 60);
            btnAdicionarProd.Click += btnAdicionarProd_Click;
            // 
            // lblQuantidade
            // 
            lblQuantidade.BackColor = Color.Transparent;
            lblQuantidade.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuantidade.ForeColor = Color.FromArgb(64, 64, 64);
            lblQuantidade.Location = new Point(235, 156);
            lblQuantidade.Name = "lblQuantidade";
            lblQuantidade.Size = new Size(40, 33);
            lblQuantidade.TabIndex = 1;
            lblQuantidade.Text = "1";
            lblQuantidade.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnMenos
            // 
            btnMenos.BorderColor = Color.FromArgb(220, 223, 230);
            btnMenos.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnMenos.DangerColor = Color.FromArgb(245, 108, 108);
            btnMenos.DefaultColor = Color.FromArgb(255, 255, 255);
            btnMenos.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenos.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnMenos.InfoColor = Color.FromArgb(144, 147, 153);
            btnMenos.Location = new Point(201, 156);
            btnMenos.Name = "btnMenos";
            btnMenos.PrimaryColor = Color.FromArgb(192, 0, 0);
            btnMenos.Size = new Size(28, 28);
            btnMenos.SuccessColor = Color.FromArgb(103, 194, 58);
            btnMenos.TabIndex = 2;
            btnMenos.Text = "-";
            btnMenos.TextColor = Color.White;
            btnMenos.WarningColor = Color.FromArgb(230, 162, 60);
            btnMenos.Click += btnMenos_Click;
            // 
            // ctrCardProduto
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            Controls.Add(btnAdicionarProd);
            Controls.Add(btnMenos);
            Controls.Add(btnMais);
            Controls.Add(lblQuantidade);
            Controls.Add(lblPreco);
            Controls.Add(lblDescricao);
            Controls.Add(lblNome);
            Controls.Add(picProduto);
            Name = "ctrCardProduto";
            Size = new Size(456, 193);
            ((System.ComponentModel.ISupportInitialize)picProduto).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.HopePictureBox picProduto;
        private ReaLTaiizor.Controls.HeaderLabel lblNome;
        private ReaLTaiizor.Controls.HeaderLabel lblDescricao;
        private ReaLTaiizor.Controls.HeaderLabel lblPreco;
        private ReaLTaiizor.Controls.HopeRoundButton hopeRoundButton1;
        private ReaLTaiizor.Controls.HopeRoundButton btnSubtrair;
        private ReaLTaiizor.Controls.HopeRoundButton btnMais;
        private ReaLTaiizor.Controls.HopeRoundButton btnAdicionarProd;
        private ReaLTaiizor.Controls.HeaderLabel lblQuantidade;
        private ReaLTaiizor.Controls.HopeRoundButton btnMenos;
    }
}
