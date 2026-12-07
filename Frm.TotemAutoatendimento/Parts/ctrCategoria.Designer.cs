namespace Frm.TotemAutoatendimento.Parts
{
    partial class ctrCategoria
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
            lblCategoria = new ReaLTaiizor.Controls.HeaderLabel();
            picCategoria = new ReaLTaiizor.Controls.HopePictureBox();
            ((System.ComponentModel.ISupportInitialize)picCategoria).BeginInit();
            SuspendLayout();
            // 
            // lblCategoria
            // 
            lblCategoria.BackColor = Color.Transparent;
            lblCategoria.Font = new Font("Segoe UI Semibold", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCategoria.ForeColor = Color.FromArgb(64, 64, 64);
            lblCategoria.Location = new Point(66, 30);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(138, 27);
            lblCategoria.TabIndex = 1;
            lblCategoria.Text = "Acompanhamento";
            lblCategoria.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // picCategoria
            // 
            picCategoria.BackColor = Color.FromArgb(192, 196, 204);
            picCategoria.Location = new Point(10, 20);
            picCategoria.Name = "picCategoria";
            picCategoria.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            picCategoria.Size = new Size(50, 50);
            picCategoria.SizeMode = PictureBoxSizeMode.Zoom;
            picCategoria.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            picCategoria.TabIndex = 2;
            picCategoria.TabStop = false;
            picCategoria.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            // 
            // ctrCategoria
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(picCategoria);
            Controls.Add(lblCategoria);
            Name = "ctrCategoria";
            Size = new Size(209, 93);
            ((System.ComponentModel.ISupportInitialize)picCategoria).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.HopePictureBox hopePictureBox1;
        private ReaLTaiizor.Controls.HeaderLabel lblCategoria;
        private ReaLTaiizor.Controls.HopePictureBox picCategoria;
    }
}
