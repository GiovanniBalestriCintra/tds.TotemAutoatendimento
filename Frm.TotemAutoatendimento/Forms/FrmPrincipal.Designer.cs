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
            headerLabel1 = new ReaLTaiizor.Controls.HeaderLabel();
            flpProdutos = new FlowLayoutPanel();
            headerLabel2 = new ReaLTaiizor.Controls.HeaderLabel();
            airFrmCategoria = new ReaLTaiizor.Forms.AirForm();
            headerLabel3 = new ReaLTaiizor.Controls.HeaderLabel();
            airFrmCategoria.SuspendLayout();
            SuspendLayout();
            // 
            // flpCategorias
            // 
            flpCategorias.AutoScroll = true;
            flpCategorias.Location = new Point(0, 30);
            flpCategorias.Name = "flpCategorias";
            flpCategorias.Padding = new Padding(10);
            flpCategorias.Size = new Size(216, 417);
            flpCategorias.TabIndex = 0;
            // 
            // headerLabel1
            // 
            headerLabel1.BackColor = Color.Transparent;
            headerLabel1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            headerLabel1.ForeColor = Color.FromArgb(64, 64, 64);
            headerLabel1.Location = new Point(12, 3);
            headerLabel1.Name = "headerLabel1";
            headerLabel1.Size = new Size(193, 22);
            headerLabel1.TabIndex = 0;
            headerLabel1.Text = "Categoria";
            headerLabel1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // flpProdutos
            // 
            flpProdutos.AutoScroll = true;
            flpProdutos.Location = new Point(222, 30);
            flpProdutos.Name = "flpProdutos";
            flpProdutos.Padding = new Padding(10);
            flpProdutos.Size = new Size(599, 417);
            flpProdutos.TabIndex = 1;
            // 
            // headerLabel2
            // 
            headerLabel2.BackColor = Color.Transparent;
            headerLabel2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            headerLabel2.ForeColor = Color.FromArgb(64, 64, 64);
            headerLabel2.Location = new Point(222, 3);
            headerLabel2.Name = "headerLabel2";
            headerLabel2.Size = new Size(552, 22);
            headerLabel2.TabIndex = 0;
            headerLabel2.Text = "Produtos";
            headerLabel2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // airFrmCategoria
            // 
            airFrmCategoria.BackColor = Color.White;
            airFrmCategoria.BorderStyle = FormBorderStyle.None;
            airFrmCategoria.Controls.Add(headerLabel1);
            airFrmCategoria.Controls.Add(headerLabel3);
            airFrmCategoria.Controls.Add(headerLabel2);
            airFrmCategoria.Controls.Add(flpProdutos);
            airFrmCategoria.Controls.Add(flpCategorias);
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
            airFrmCategoria.Size = new Size(1109, 454);
            airFrmCategoria.SmartBounds = true;
            airFrmCategoria.StartPosition = FormStartPosition.CenterScreen;
            airFrmCategoria.TabIndex = 0;
            airFrmCategoria.TransparencyKey = Color.Fuchsia;
            airFrmCategoria.Transparent = false;
            // 
            // headerLabel3
            // 
            headerLabel3.BackColor = Color.Transparent;
            headerLabel3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            headerLabel3.ForeColor = Color.FromArgb(64, 64, 64);
            headerLabel3.Location = new Point(825, 3);
            headerLabel3.Name = "headerLabel3";
            headerLabel3.Size = new Size(251, 22);
            headerLabel3.TabIndex = 0;
            headerLabel3.Text = "Carrinho";
            headerLabel3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrmPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1109, 454);
            Controls.Add(airFrmCategoria);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmCategorias";
            TransparencyKey = Color.Fuchsia;
            Load += frmCategorias_Load;
            airFrmCategoria.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private ReaLTaiizor.Controls.HeaderLabel lblEscolhaCat;
        private FlowLayoutPanel flowLayoutPanel1;
        private ReaLTaiizor.Controls.HeaderLabel lblProdutos;
        private FlowLayoutPanel flpCategorias;
        private FlowLayoutPanel flpProdutos;
        private ReaLTaiizor.Controls.HeaderLabel headerLabel1;
        private ReaLTaiizor.Forms.AirForm airFrmCategoria;
        private ReaLTaiizor.Controls.HeaderLabel headerLabel2;
        private ReaLTaiizor.Controls.HeaderLabel headerLabel3;
    }
}