namespace Frm.TotemAutoatendimento.Forms
{
    partial class FrmTelaInicial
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmTelaInicial));
            airFormInicial = new ReaLTaiizor.Forms.AirForm();
            lblSubtitulo = new ReaLTaiizor.Controls.HeaderLabel();
            lblBemVindo = new ReaLTaiizor.Controls.HeaderLabel();
            btnIniciar = new ReaLTaiizor.Controls.HopeRoundButton();
            picLogo = new ReaLTaiizor.Controls.HopePictureBox();
            airFormInicial.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // airFormInicial
            // 
            airFormInicial.BackColor = Color.White;
            airFormInicial.BorderStyle = FormBorderStyle.None;
            airFormInicial.Controls.Add(lblSubtitulo);
            airFormInicial.Controls.Add(lblBemVindo);
            airFormInicial.Controls.Add(btnIniciar);
            airFormInicial.Controls.Add(picLogo);
            airFormInicial.Customization = "AAAA/1paWv9ycnL/";
            airFormInicial.Dock = DockStyle.Fill;
            airFormInicial.Font = new Font("Segoe UI", 9F);
            airFormInicial.Image = null;
            airFormInicial.Location = new Point(0, 0);
            airFormInicial.MinimumSize = new Size(112, 35);
            airFormInicial.Movable = true;
            airFormInicial.Name = "airFormInicial";
            airFormInicial.NoRounding = false;
            airFormInicial.Sizable = true;
            airFormInicial.Size = new Size(800, 450);
            airFormInicial.SmartBounds = true;
            airFormInicial.StartPosition = FormStartPosition.CenterScreen;
            airFormInicial.TabIndex = 0;
            airFormInicial.Text = "Totem Autoatendimento";
            airFormInicial.TransparencyKey = Color.Fuchsia;
            airFormInicial.Transparent = false;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.BackColor = Color.Transparent;
            lblSubtitulo.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitulo.ForeColor = Color.FromArgb(64, 64, 64);
            lblSubtitulo.Location = new Point(250, 246);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(290, 20);
            lblSubtitulo.TabIndex = 4;
            lblSubtitulo.Text = "Faça seu pedido de forma rápida e prática";
            // 
            // lblBemVindo
            // 
            lblBemVindo.AutoSize = true;
            lblBemVindo.BackColor = Color.Transparent;
            lblBemVindo.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBemVindo.ForeColor = Color.FromArgb(64, 64, 64);
            lblBemVindo.Location = new Point(280, 215);
            lblBemVindo.Name = "lblBemVindo";
            lblBemVindo.Size = new Size(231, 31);
            lblBemVindo.TabIndex = 4;
            lblBemVindo.Text = "Bem-vindo ao Totem";
            // 
            // btnIniciar
            // 
            btnIniciar.BorderColor = Color.FromArgb(220, 223, 230);
            btnIniciar.ButtonType = ReaLTaiizor.Util.HopeButtonType.Primary;
            btnIniciar.DangerColor = Color.FromArgb(245, 108, 108);
            btnIniciar.DefaultColor = Color.FromArgb(255, 255, 255);
            btnIniciar.Font = new Font("Segoe UI", 12F);
            btnIniciar.HoverTextColor = Color.FromArgb(48, 49, 51);
            btnIniciar.InfoColor = Color.FromArgb(144, 147, 153);
            btnIniciar.Location = new Point(276, 297);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.PrimaryColor = Color.FromArgb(192, 0, 0);
            btnIniciar.Size = new Size(238, 50);
            btnIniciar.SuccessColor = Color.FromArgb(103, 194, 58);
            btnIniciar.TabIndex = 3;
            btnIniciar.Text = "Iniciar Pedido";
            btnIniciar.TextColor = Color.White;
            btnIniciar.WarningColor = Color.FromArgb(230, 162, 60);
            btnIniciar.Click += btnIniciar_Click;
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.FromArgb(192, 196, 204);
            picLogo.Image = Properties.Resources.logoAutoatendimento;
            picLogo.Location = new Point(308, 59);
            picLogo.Name = "picLogo";
            picLogo.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            picLogo.Size = new Size(174, 143);
            picLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            picLogo.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            picLogo.TabIndex = 2;
            picLogo.TabStop = false;
            picLogo.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            // 
            // FrmTelaInicial
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(airFormInicial);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximumSize = new Size(1920, 1140);
            MinimumSize = new Size(261, 61);
            Name = "FrmTelaInicial";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "themeForm1";
            TransparencyKey = Color.Fuchsia;
            airFormInicial.ResumeLayout(false);
            airFormInicial.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Forms.AirForm airFormInicial;
        private ReaLTaiizor.Controls.HopePictureBox picLogo;
        private ReaLTaiizor.Controls.HopeRoundButton btnIniciar;
        private ReaLTaiizor.Controls.HeaderLabel lblSubtitulo;
        private ReaLTaiizor.Controls.HeaderLabel lblBemVindo;
    }
}