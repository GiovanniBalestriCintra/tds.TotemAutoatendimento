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
            btnSubtrair = new ReaLTaiizor.Controls.HopeRoundButton();
            btnAdicionar = new ReaLTaiizor.Controls.HopeRoundButton();
            btnAdicionarProd = new ReaLTaiizor.Controls.HopeRoundButton();
            lblQuantidade = new ReaLTaiizor.Controls.HeaderLabel();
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
            lblNome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblDescricao
            // 
            lblDescricao.BackColor = Color.Transparent;
            lblDescricao.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescricao.ForeColor = Color.FromArgb(64, 64, 64);
            lblDescricao.Location = new Point(196, 45);
            lblDescricao.Name = "lblDescricao";
            lblDescricao.Size = new Size(229, 68);
            lblDescricao.TabIndex = 1;
            lblDescricao.Text = "Descricao";
            lblDescricao.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPreco
            // 
            lblPreco.BackColor = Color.Transparent;
            lblPreco.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPreco.ForeColor = Color.FromArgb(64, 64, 64);
            lblPreco.Location = new Point(196, 113);
            lblPreco.Name = "lblPreco";
            lblPreco.Size = new Size(229, 33);
            lblPreco.TabIndex = 1;
            lblPreco.Text = "Preco";
            lblPreco.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnSubtrair
            // 
            btnSubtrair.BorderColor = Color.FromArgb(220, 223, 230);
            btnSubtrair.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnSubtrair.DangerColor = Color.FromArgb(245, 108, 108);
            btnSubtrair.DefaultColor = Color.FromArgb(255, 255, 255);
            btnSubtrair.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSubtrair.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnSubtrair.InfoColor = Color.FromArgb(144, 147, 153);
            btnSubtrair.Location = new Point(293, 158);
            btnSubtrair.Name = "btnSubtrair";
            btnSubtrair.PrimaryColor = Color.FromArgb(192, 0, 0);
            btnSubtrair.Size = new Size(28, 28);
            btnSubtrair.SuccessColor = Color.FromArgb(103, 194, 58);
            btnSubtrair.TabIndex = 2;
            btnSubtrair.Text = "-";
            btnSubtrair.TextColor = Color.White;
            btnSubtrair.WarningColor = Color.FromArgb(230, 162, 60);
            // 
            // btnAdicionar
            // 
            btnAdicionar.BorderColor = Color.FromArgb(220, 223, 230);
            btnAdicionar.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnAdicionar.DangerColor = Color.FromArgb(245, 108, 108);
            btnAdicionar.DefaultColor = Color.FromArgb(255, 255, 255);
            btnAdicionar.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdicionar.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnAdicionar.InfoColor = Color.FromArgb(144, 147, 153);
            btnAdicionar.Location = new Point(202, 158);
            btnAdicionar.Name = "btnAdicionar";
            btnAdicionar.PrimaryColor = Color.FromArgb(192, 0, 0);
            btnAdicionar.Size = new Size(28, 28);
            btnAdicionar.SuccessColor = Color.FromArgb(103, 194, 58);
            btnAdicionar.TabIndex = 2;
            btnAdicionar.Text = "+";
            btnAdicionar.TextColor = Color.White;
            btnAdicionar.WarningColor = Color.FromArgb(230, 162, 60);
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
            btnAdicionarProd.Location = new Point(327, 163);
            btnAdicionarProd.Name = "btnAdicionarProd";
            btnAdicionarProd.PrimaryColor = Color.FromArgb(192, 0, 0);
            btnAdicionarProd.Size = new Size(98, 23);
            btnAdicionarProd.SuccessColor = Color.FromArgb(103, 194, 58);
            btnAdicionarProd.TabIndex = 2;
            btnAdicionarProd.Text = "Adicionar";
            btnAdicionarProd.TextColor = Color.White;
            btnAdicionarProd.WarningColor = Color.FromArgb(230, 162, 60);
            // 
            // lblQuantidade
            // 
            lblQuantidade.BackColor = Color.Transparent;
            lblQuantidade.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuantidade.ForeColor = Color.FromArgb(64, 64, 64);
            lblQuantidade.Location = new Point(235, 156);
            lblQuantidade.Name = "lblQuantidade";
            lblQuantidade.Size = new Size(54, 33);
            lblQuantidade.TabIndex = 1;
            lblQuantidade.Text = "1";
            lblQuantidade.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ctrCardProduto
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnAdicionarProd);
            Controls.Add(btnAdicionar);
            Controls.Add(btnSubtrair);
            Controls.Add(lblQuantidade);
            Controls.Add(lblPreco);
            Controls.Add(lblDescricao);
            Controls.Add(lblNome);
            Controls.Add(picProduto);
            Name = "ctrCardProduto";
            Size = new Size(445, 193);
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
        private ReaLTaiizor.Controls.HopeRoundButton btnAdicionar;
        private ReaLTaiizor.Controls.HopeRoundButton btnAdicionarProd;
        private ReaLTaiizor.Controls.HeaderLabel lblQuantidade;
    }
}
