namespace RedSocial
{
    partial class FormPrincipal
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.Panel      pnlHeader;
        private System.Windows.Forms.Panel      pnlNav;
        private System.Windows.Forms.Button     btnFeed;
        private System.Windows.Forms.Button     btnPerfil;
        private System.Windows.Forms.Button     btnCuenta;
        private System.Windows.Forms.PictureBox picGatoNav;

        private void InitializeComponent()
        {
            this.pnlHeader  = new System.Windows.Forms.Panel();
            this.pnlNav     = new System.Windows.Forms.Panel();
            this.btnFeed    = new System.Windows.Forms.Button();
            this.btnPerfil  = new System.Windows.Forms.Button();
            this.btnCuenta  = new System.Windows.Forms.Button();
            this.pnlFeed    = new System.Windows.Forms.Panel();
            this.pnlPerfil  = new System.Windows.Forms.Panel();
            this.pnlCuenta  = new System.Windows.Forms.Panel();
            this.picGatoNav = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picGatoNav)).BeginInit();
            this.SuspendLayout();

            this.pnlHeader.Dock   = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Height = 60;

            this.pnlNav.Dock      = System.Windows.Forms.DockStyle.Left;
            this.pnlNav.Width     = 180;
            this.pnlNav.BackColor = System.Drawing.Color.White;

            this.btnFeed.Text      = "  Inicio";
            this.btnFeed.Top       = 20;
            this.btnFeed.Left      = 0;
            this.btnFeed.Width     = 180;
            this.btnFeed.Height    = 52;
            this.btnFeed.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFeed.BackColor = System.Drawing.Color.FromArgb(252, 231, 243);
            this.btnFeed.ForeColor = System.Drawing.Color.FromArgb(139, 92, 246);
            this.btnFeed.Font      = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnFeed.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFeed.Padding   = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnFeed.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnFeed.FlatAppearance.BorderSize = 0;

            this.btnPerfil.Text      = "  Perfil";
            this.btnPerfil.Top       = 76;
            this.btnPerfil.Left      = 0;
            this.btnPerfil.Width     = 180;
            this.btnPerfil.Height    = 52;
            this.btnPerfil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPerfil.BackColor = System.Drawing.Color.White;
            this.btnPerfil.ForeColor = System.Drawing.Color.FromArgb(107, 79, 160);
            this.btnPerfil.Font      = new System.Drawing.Font("Segoe UI", 10F);
            this.btnPerfil.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPerfil.Padding   = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnPerfil.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnPerfil.FlatAppearance.BorderSize = 0;

            this.btnCuenta.Text      = "  Cuenta";
            this.btnCuenta.Top       = 132;
            this.btnCuenta.Left      = 0;
            this.btnCuenta.Width     = 180;
            this.btnCuenta.Height    = 52;
            this.btnCuenta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCuenta.BackColor = System.Drawing.Color.White;
            this.btnCuenta.ForeColor = System.Drawing.Color.FromArgb(107, 79, 160);
            this.btnCuenta.Font      = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCuenta.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCuenta.Padding   = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.btnCuenta.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnCuenta.FlatAppearance.BorderSize = 0;

            this.picGatoNav.Size      = new System.Drawing.Size(160, 120);
            this.picGatoNav.Left      = 10;
            this.picGatoNav.Top       = 400;
            this.picGatoNav.Anchor    = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.picGatoNav.SizeMode  = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picGatoNav.BackColor = System.Drawing.Color.White;

            this.pnlFeed.Left       = 180;
            this.pnlFeed.Top        = 60;
            this.pnlFeed.BackColor  = System.Drawing.Color.FromArgb(253, 244, 255);
            this.pnlFeed.AutoScroll = true;
            this.pnlFeed.Visible    = true;
            this.pnlFeed.Anchor     = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;

            this.pnlPerfil.Left       = 180;
            this.pnlPerfil.Top        = 60;
            this.pnlPerfil.BackColor  = System.Drawing.Color.FromArgb(253, 244, 255);
            this.pnlPerfil.AutoScroll = true;
            this.pnlPerfil.Visible    = false;
            this.pnlPerfil.Anchor     = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;

            this.pnlCuenta.Left       = 180;
            this.pnlCuenta.Top        = 60;
            this.pnlCuenta.BackColor  = System.Drawing.Color.FromArgb(253, 244, 255);
            this.pnlCuenta.AutoScroll = true;
            this.pnlCuenta.Visible    = false;
            this.pnlCuenta.Anchor     = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;

            this.pnlNav.Controls.Add(this.btnFeed);
            this.pnlNav.Controls.Add(this.btnPerfil);
            this.pnlNav.Controls.Add(this.btnCuenta);
            this.pnlNav.Controls.Add(this.picGatoNav);

            this.Controls.Add(this.pnlFeed);
            this.Controls.Add(this.pnlPerfil);
            this.Controls.Add(this.pnlCuenta);
            this.Controls.Add(this.pnlNav);
            this.Controls.Add(this.pnlHeader);

            ((System.ComponentModel.ISupportInitialize)(this.picGatoNav)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
