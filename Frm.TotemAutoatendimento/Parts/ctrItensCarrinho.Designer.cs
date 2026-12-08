namespace Frm.TotemAutoatendimento.Parts
{
    partial class ctrItensCarrinho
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
            lblNomeProduto = new ReaLTaiizor.Controls.HeaderLabel();
            lblQuantidade = new ReaLTaiizor.Controls.HeaderLabel();
            lblPreco = new ReaLTaiizor.Controls.HeaderLabel();
            btnMais = new ReaLTaiizor.Controls.HopeRoundButton();
            btnMenos = new ReaLTaiizor.Controls.HopeRoundButton();
            btnExcluir = new ReaLTaiizor.Controls.HopeRoundButton();
            picProduto = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picProduto).BeginInit();
            SuspendLayout();
            // 
            // lblNomeProduto
            // 
            lblNomeProduto.AutoSize = true;
            lblNomeProduto.BackColor = Color.Transparent;
            lblNomeProduto.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNomeProduto.ForeColor = Color.FromArgb(64, 64, 64);
            lblNomeProduto.Location = new Point(75, 7);
            lblNomeProduto.Name = "lblNomeProduto";
            lblNomeProduto.Size = new Size(54, 23);
            lblNomeProduto.TabIndex = 0;
            lblNomeProduto.Text = "nome";
            // 
            // lblQuantidade
            // 
            lblQuantidade.AutoSize = true;
            lblQuantidade.BackColor = Color.Transparent;
            lblQuantidade.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblQuantidade.ForeColor = Color.FromArgb(64, 64, 64);
            lblQuantidade.Location = new Point(187, 38);
            lblQuantidade.Name = "lblQuantidade";
            lblQuantidade.Size = new Size(27, 23);
            lblQuantidade.TabIndex = 0;
            lblQuantidade.Text = "1x";
            // 
            // lblPreco
            // 
            lblPreco.AutoSize = true;
            lblPreco.BackColor = Color.Transparent;
            lblPreco.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPreco.ForeColor = Color.FromArgb(64, 64, 64);
            lblPreco.Location = new Point(75, 31);
            lblPreco.Name = "lblPreco";
            lblPreco.Size = new Size(65, 23);
            lblPreco.TabIndex = 0;
            lblPreco.Text = "R$ 0,00";
            // 
            // btnMais
            // 
            btnMais.BorderColor = Color.FromArgb(220, 223, 230);
            btnMais.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnMais.DangerColor = Color.FromArgb(245, 108, 108);
            btnMais.DefaultColor = Color.FromArgb(255, 255, 255);
            btnMais.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMais.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnMais.InfoColor = Color.FromArgb(144, 147, 153);
            btnMais.Location = new Point(220, 41);
            btnMais.Name = "btnMais";
            btnMais.PrimaryColor = Color.FromArgb(192, 0, 0);
            btnMais.Size = new Size(20, 20);
            btnMais.SuccessColor = Color.FromArgb(103, 194, 58);
            btnMais.TabIndex = 3;
            btnMais.Text = "+";
            btnMais.TextColor = Color.White;
            btnMais.WarningColor = Color.FromArgb(230, 162, 60);
            // 
            // btnMenos
            // 
            btnMenos.BorderColor = Color.FromArgb(220, 223, 230);
            btnMenos.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnMenos.DangerColor = Color.FromArgb(245, 108, 108);
            btnMenos.DefaultColor = Color.FromArgb(255, 255, 255);
            btnMenos.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenos.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnMenos.InfoColor = Color.FromArgb(144, 147, 153);
            btnMenos.Location = new Point(245, 41);
            btnMenos.Name = "btnMenos";
            btnMenos.PrimaryColor = Color.FromArgb(192, 0, 0);
            btnMenos.Size = new Size(20, 20);
            btnMenos.SuccessColor = Color.FromArgb(103, 194, 58);
            btnMenos.TabIndex = 4;
            btnMenos.Text = "-";
            btnMenos.TextColor = Color.White;
            btnMenos.WarningColor = Color.FromArgb(230, 162, 60);
            // 
            // btnExcluir
            // 
            btnExcluir.BorderColor = Color.FromArgb(220, 223, 230);
            btnExcluir.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnExcluir.DangerColor = Color.FromArgb(245, 108, 108);
            btnExcluir.DefaultColor = Color.FromArgb(255, 255, 255);
            btnExcluir.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExcluir.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnExcluir.InfoColor = Color.FromArgb(144, 147, 153);
            btnExcluir.Location = new Point(270, 41);
            btnExcluir.Name = "btnExcluir";
            btnExcluir.PrimaryColor = Color.FromArgb(192, 0, 0);
            btnExcluir.Size = new Size(20, 20);
            btnExcluir.SuccessColor = Color.FromArgb(103, 194, 58);
            btnExcluir.TabIndex = 4;
            btnExcluir.Text = "❌";
            btnExcluir.TextColor = Color.White;
            btnExcluir.WarningColor = Color.FromArgb(230, 162, 60);
            // 
            // picProduto
            // 
            picProduto.Location = new Point(13, 7);
            picProduto.Name = "picProduto";
            picProduto.Size = new Size(46, 47);
            picProduto.TabIndex = 5;
            picProduto.TabStop = false;
            // 
            // ctrItensCarrinho
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(picProduto);
            Controls.Add(btnExcluir);
            Controls.Add(btnMenos);
            Controls.Add(btnMais);
            Controls.Add(lblPreco);
            Controls.Add(lblQuantidade);
            Controls.Add(lblNomeProduto);
            Name = "ctrItensCarrinho";
            Size = new Size(299, 68);
            ((System.ComponentModel.ISupportInitialize)picProduto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ReaLTaiizor.Controls.HeaderLabel lblNomeProduto;
        private ReaLTaiizor.Controls.HeaderLabel lblQuantidade;
        private ReaLTaiizor.Controls.HeaderLabel lblPreco;
        private ReaLTaiizor.Controls.HopeRoundButton btnMais;
        private ReaLTaiizor.Controls.HopeRoundButton btnMenos;
        private ReaLTaiizor.Controls.HopeRoundButton btnExcluir;
        private PictureBox picProduto;
    }
}
