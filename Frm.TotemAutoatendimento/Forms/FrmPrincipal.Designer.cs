namespace Frm.TotemAutoatendimento.Forms
{
    partial class FrmPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPrincipal));
            flpCategorias = new FlowLayoutPanel();
            flpProdutos = new FlowLayoutPanel();
            airFrmCategoria = new ReaLTaiizor.Forms.AirForm();
            headerLabel1 = new ReaLTaiizor.Controls.HeaderLabel();
            panel1 = new Panel();
            lblNomeBanner = new ReaLTaiizor.Controls.HeaderLabel();
            pictureBox1 = new PictureBox();
            flpCarrinho = new FlowLayoutPanel();
            pnlPerfumariaCategoria = new Panel();
            pnlRodape = new Panel();
            btnVoltar = new ReaLTaiizor.Controls.HopeRoundButton();
            btnFinalizar = new ReaLTaiizor.Controls.HopeRoundButton();
            lblTotal = new ReaLTaiizor.Controls.HeaderLabel();
            airFrmCategoria.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlRodape.SuspendLayout();
            SuspendLayout();
            // 
            // flpCategorias
            // 
            flpCategorias.AutoScroll = true;
            flpCategorias.BackColor = Color.FromArgb(230, 230, 230);
            flpCategorias.Location = new Point(16, 110);
            flpCategorias.Name = "flpCategorias";
            flpCategorias.Padding = new Padding(5);
            flpCategorias.Size = new Size(979, 103);
            flpCategorias.TabIndex = 0;
            flpCategorias.WrapContents = false;
            // 
            // flpProdutos
            // 
            flpProdutos.AutoScroll = true;
            flpProdutos.BackColor = Color.FromArgb(230, 230, 230);
            flpProdutos.Location = new Point(16, 219);
            flpProdutos.Name = "flpProdutos";
            flpProdutos.Padding = new Padding(10);
            flpProdutos.Size = new Size(979, 463);
            flpProdutos.TabIndex = 1;
            // 
            // airFrmCategoria
            // 
            airFrmCategoria.BackColor = Color.White;
            airFrmCategoria.BorderStyle = FormBorderStyle.None;
            airFrmCategoria.Controls.Add(headerLabel1);
            airFrmCategoria.Controls.Add(panel1);
            airFrmCategoria.Controls.Add(flpCarrinho);
            airFrmCategoria.Controls.Add(flpProdutos);
            airFrmCategoria.Controls.Add(flpCategorias);
            airFrmCategoria.Controls.Add(pnlPerfumariaCategoria);
            airFrmCategoria.Controls.Add(pnlRodape);
            airFrmCategoria.Customization = "AAAA/1paWv9ycnL/";
            airFrmCategoria.Dock = DockStyle.Fill;
            airFrmCategoria.Font = new Font("Segoe UI", 9F);
            airFrmCategoria.Image = null;
            airFrmCategoria.Location = new Point(0, 0);
            airFrmCategoria.MinimumSize = new Size(112, 35);
            airFrmCategoria.Movable = true;
            airFrmCategoria.Name = "airFrmCategoria";
            airFrmCategoria.NoRounding = false;
            airFrmCategoria.Sizable = true;
            airFrmCategoria.Size = new Size(1325, 737);
            airFrmCategoria.SmartBounds = true;
            airFrmCategoria.StartPosition = FormStartPosition.CenterScreen;
            airFrmCategoria.TabIndex = 0;
            airFrmCategoria.TransparencyKey = Color.Fuchsia;
            airFrmCategoria.Transparent = false;
            // 
            // headerLabel1
            // 
            headerLabel1.AutoSize = true;
            headerLabel1.BackColor = Color.Transparent;
            headerLabel1.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            headerLabel1.ForeColor = Color.FromArgb(64, 64, 64);
            headerLabel1.Location = new Point(1007, 103);
            headerLabel1.Name = "headerLabel1";
            headerLabel1.Size = new Size(83, 25);
            headerLabel1.TabIndex = 0;
            headerLabel1.Text = "Carrinho";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(220, 38, 38);
            panel1.Controls.Add(lblNomeBanner);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1325, 100);
            panel1.TabIndex = 4;
            // 
            // lblNomeBanner
            // 
            lblNomeBanner.AutoSize = true;
            lblNomeBanner.BackColor = Color.Transparent;
            lblNomeBanner.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNomeBanner.ForeColor = Color.FromArgb(255, 255, 255);
            lblNomeBanner.Location = new Point(166, 29);
            lblNomeBanner.Name = "lblNomeBanner";
            lblNomeBanner.Size = new Size(329, 38);
            lblNomeBanner.TabIndex = 1;
            lblNomeBanner.Text = "Totem Autoatendimento";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.logoAutoatendimentoInicial;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(132, 98);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // flpCarrinho
            // 
            flpCarrinho.AutoScroll = true;
            flpCarrinho.BackColor = Color.FromArgb(230, 230, 230);
            flpCarrinho.Location = new Point(1007, 135);
            flpCarrinho.Name = "flpCarrinho";
            flpCarrinho.Size = new Size(303, 551);
            flpCarrinho.TabIndex = 2;
            // 
            // pnlPerfumariaCategoria
            // 
            pnlPerfumariaCategoria.BackColor = Color.FromArgb(230, 230, 230);
            pnlPerfumariaCategoria.Location = new Point(16, 110);
            pnlPerfumariaCategoria.Name = "pnlPerfumariaCategoria";
            pnlPerfumariaCategoria.Size = new Size(979, 92);
            pnlPerfumariaCategoria.TabIndex = 3;
            // 
            // pnlRodape
            // 
            pnlRodape.BackColor = Color.FromArgb(220, 38, 38);
            pnlRodape.Controls.Add(btnVoltar);
            pnlRodape.Controls.Add(btnFinalizar);
            pnlRodape.Controls.Add(lblTotal);
            pnlRodape.Location = new Point(0, 688);
            pnlRodape.Name = "pnlRodape";
            pnlRodape.Size = new Size(1325, 49);
            pnlRodape.TabIndex = 8;
            // 
            // btnVoltar
            // 
            btnVoltar.BackColor = Color.FromArgb(220, 38, 38);
            btnVoltar.BorderColor = Color.FromArgb(220, 223, 230);
            btnVoltar.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnVoltar.DangerColor = Color.FromArgb(245, 108, 108);
            btnVoltar.DefaultColor = Color.FromArgb(255, 255, 255);
            btnVoltar.Font = new Font("Segoe UI", 12F);
            btnVoltar.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnVoltar.InfoColor = Color.FromArgb(144, 147, 153);
            btnVoltar.Location = new Point(17, 11);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.PrimaryColor = Color.FromArgb(224, 224, 224);
            btnVoltar.Size = new Size(150, 25);
            btnVoltar.SuccessColor = Color.FromArgb(103, 194, 58);
            btnVoltar.TabIndex = 8;
            btnVoltar.Text = "Cancelar";
            btnVoltar.TextColor = Color.Black;
            btnVoltar.WarningColor = Color.FromArgb(230, 162, 60);
            btnVoltar.Click += btnVoltar_Click;
            // 
            // btnFinalizar
            // 
            btnFinalizar.BorderColor = Color.FromArgb(220, 223, 230);
            btnFinalizar.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnFinalizar.DangerColor = Color.FromArgb(245, 108, 108);
            btnFinalizar.DefaultColor = Color.FromArgb(255, 255, 255);
            btnFinalizar.Font = new Font("Segoe UI", 12F);
            btnFinalizar.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnFinalizar.InfoColor = Color.FromArgb(144, 147, 153);
            btnFinalizar.Location = new Point(1163, 11);
            btnFinalizar.Name = "btnFinalizar";
            btnFinalizar.PrimaryColor = Color.FromArgb(224, 224, 224);
            btnFinalizar.Size = new Size(150, 25);
            btnFinalizar.SuccessColor = Color.FromArgb(103, 194, 58);
            btnFinalizar.TabIndex = 7;
            btnFinalizar.Text = "Finalizar";
            btnFinalizar.TextColor = Color.Black;
            btnFinalizar.WarningColor = Color.FromArgb(230, 162, 60);
            btnFinalizar.Click += btnFinalizar_Click;
            // 
            // lblTotal
            // 
            lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblTotal.BackColor = Color.Transparent;
            lblTotal.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.White;
            lblTotal.Location = new Point(795, 3);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(362, 40);
            lblTotal.TabIndex = 6;
            lblTotal.Text = "Total";
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1325, 737);
            Controls.Add(airFrmCategoria);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmCategorias";
            TransparencyKey = Color.Fuchsia;
            Load += frmCategorias_Load;
            airFrmCategoria.ResumeLayout(false);
            airFrmCategoria.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlRodape.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private ReaLTaiizor.Controls.HeaderLabel lblEscolhaCat;
        private FlowLayoutPanel flowLayoutPanel1;
        private ReaLTaiizor.Controls.HeaderLabel lblProdutos;
        private FlowLayoutPanel flpCategorias;
        private FlowLayoutPanel flpProdutos;
        private ReaLTaiizor.Controls.HeaderLabel lblNomeBanner;
        private ReaLTaiizor.Forms.AirForm airFrmCategoria;
        private ReaLTaiizor.Controls.HeaderLabel headerLabel2;
        private ReaLTaiizor.Controls.HeaderLabel headerLabel3;
        private FlowLayoutPanel flpCarrinho;
        private Panel panel1;
        private PictureBox pictureBox1;
        private ReaLTaiizor.Controls.HeaderLabel lblTotal;
        private Panel pnlRodape;
        private ReaLTaiizor.Controls.HopeRoundButton btnVoltar;
        private ReaLTaiizor.Controls.HopeRoundButton btnFinalizar;
        private ReaLTaiizor.Controls.HeaderLabel headerLabel1;
        private Panel pnlPerfumariaCategoria;
    }
}