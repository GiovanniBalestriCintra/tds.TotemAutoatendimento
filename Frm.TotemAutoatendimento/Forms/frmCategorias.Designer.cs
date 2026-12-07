namespace Frm.TotemAutoatendimento.Forms
{
    partial class frmCategorias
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
            airFrmCategoria = new ReaLTaiizor.Forms.AirForm();
            headerLabel1 = new ReaLTaiizor.Controls.HeaderLabel();
            flpProdutos = new FlowLayoutPanel();
            flpCategorias = new FlowLayoutPanel();
            airFrmCategoria.SuspendLayout();
            SuspendLayout();
            // 
            // airFrmCategoria
            // 
            airFrmCategoria.BackColor = Color.White;
            airFrmCategoria.BorderStyle = FormBorderStyle.None;
            airFrmCategoria.Controls.Add(headerLabel1);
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
            airFrmCategoria.Size = new Size(800, 450);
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
            headerLabel1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            headerLabel1.ForeColor = Color.FromArgb(64, 64, 64);
            headerLabel1.Location = new Point(59, 30);
            headerLabel1.Name = "headerLabel1";
            headerLabel1.Size = new Size(75, 20);
            headerLabel1.TabIndex = 0;
            headerLabel1.Text = "Categoria";
            // 
            // flpProdutos
            // 
            flpProdutos.AutoScroll = true;
            flpProdutos.Location = new Point(222, 30);
            flpProdutos.Name = "flpProdutos";
            flpProdutos.Size = new Size(578, 417);
            flpProdutos.TabIndex = 1;
            // 
            // flpCategorias
            // 
            flpCategorias.AutoScroll = true;
            flpCategorias.Location = new Point(0, 59);
            flpCategorias.Name = "flpCategorias";
            flpCategorias.Padding = new Padding(10);
            flpCategorias.Size = new Size(216, 388);
            flpCategorias.TabIndex = 0;
            // 
            // frmCategorias
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(airFrmCategoria);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmCategorias";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmCategorias";
            TransparencyKey = Color.Fuchsia;
            Load += frmCategorias_Load;
            airFrmCategoria.ResumeLayout(false);
            airFrmCategoria.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Forms.AirForm airFrmCategoria;
        private FlowLayoutPanel flpCategorias;
        private ReaLTaiizor.Controls.HeaderLabel lblEscolhaCat;
        private FlowLayoutPanel flowLayoutPanel1;
        private FlowLayoutPanel flpProdutos;
        private ReaLTaiizor.Controls.HeaderLabel headerLabel1;
    }
}