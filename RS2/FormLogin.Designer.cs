namespace RedSocial
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.TextBox    tbEmail;
        private System.Windows.Forms.TextBox    tbPassword;
        private System.Windows.Forms.Button     btnLogin;
        private System.Windows.Forms.Label      lblError;
        private System.Windows.Forms.LinkLabel  lnkRegistro;
        private System.Windows.Forms.Label      lblEmail;
        private System.Windows.Forms.Label      lblPass;
        private System.Windows.Forms.PictureBox picGato;
        private System.Windows.Forms.Label      lblBienvenido;

        private void InitializeComponent()
        {
            this.tbEmail       = new System.Windows.Forms.TextBox();
            this.tbPassword    = new System.Windows.Forms.TextBox();
            this.btnLogin      = new System.Windows.Forms.Button();
            this.lblError      = new System.Windows.Forms.Label();
            this.lnkRegistro   = new System.Windows.Forms.LinkLabel();
            this.lblEmail      = new System.Windows.Forms.Label();
            this.lblPass       = new System.Windows.Forms.Label();
            this.picGato       = new System.Windows.Forms.PictureBox();
            this.lblBienvenido = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picGato)).BeginInit();
            this.SuspendLayout();

            this.picGato.Location  = new System.Drawing.Point(155, 10);
            this.picGato.Size      = new System.Drawing.Size(130, 100);
            this.picGato.SizeMode  = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picGato.BackColor = System.Drawing.Color.Transparent;

            this.lblBienvenido.AutoSize  = false;
            this.lblBienvenido.Location  = new System.Drawing.Point(40, 115);
            this.lblBienvenido.Size      = new System.Drawing.Size(360, 22);
            this.lblBienvenido.Text      = "Bienvenido/a!";
            this.lblBienvenido.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBienvenido.Font      = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.lblBienvenido.ForeColor = System.Drawing.Color.FromArgb(107, 79, 160);
            this.lblBienvenido.BackColor = System.Drawing.Color.Transparent;

            this.lblEmail.AutoSize  = false;
            this.lblEmail.Location  = new System.Drawing.Point(40, 150);
            this.lblEmail.Size      = new System.Drawing.Size(360, 18);
            this.lblEmail.Text      = "Email";
            this.lblEmail.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(107, 79, 160);
            this.lblEmail.BackColor = System.Drawing.Color.Transparent;

            this.tbEmail.Location    = new System.Drawing.Point(40, 172);
            this.tbEmail.Size        = new System.Drawing.Size(360, 34);
            this.tbEmail.Font        = new System.Drawing.Font("Segoe UI", 10F);
            this.tbEmail.BackColor   = System.Drawing.Color.FromArgb(250, 245, 255);
            this.tbEmail.ForeColor   = System.Drawing.Color.FromArgb(31, 10, 60);
            this.tbEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbEmail.TextChanged += new System.EventHandler(this.tbEmail_TextChanged);

            this.lblPass.AutoSize  = false;
            this.lblPass.Location  = new System.Drawing.Point(40, 218);
            this.lblPass.Size      = new System.Drawing.Size(360, 18);
            this.lblPass.Text      = "Contrasena";
            this.lblPass.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPass.ForeColor = System.Drawing.Color.FromArgb(107, 79, 160);
            this.lblPass.BackColor = System.Drawing.Color.Transparent;

            this.tbPassword.Location     = new System.Drawing.Point(40, 240);
            this.tbPassword.Size         = new System.Drawing.Size(360, 34);
            this.tbPassword.Font         = new System.Drawing.Font("Segoe UI", 10F);
            this.tbPassword.BackColor    = System.Drawing.Color.FromArgb(250, 245, 255);
            this.tbPassword.ForeColor    = System.Drawing.Color.FromArgb(31, 10, 60);
            this.tbPassword.BorderStyle  = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbPassword.PasswordChar = '*';
            this.tbPassword.TextChanged += new System.EventHandler(this.tbPassword_TextChanged);

            this.lblError.AutoSize  = false;
            this.lblError.Location  = new System.Drawing.Point(40, 284);
            this.lblError.Size      = new System.Drawing.Size(360, 20);
            this.lblError.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(239, 68, 68);
            this.lblError.BackColor = System.Drawing.Color.Transparent;
            this.lblError.Visible   = false;

            this.btnLogin.Text      = "Iniciar sesion";
            this.btnLogin.Location  = new System.Drawing.Point(40, 314);
            this.btnLogin.Size      = new System.Drawing.Size(360, 46);
            this.btnLogin.Font      = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(139, 92, 246);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.Click    += new System.EventHandler(this.btnLogin_Click);

            this.lnkRegistro.AutoSize  = false;
            this.lnkRegistro.Location  = new System.Drawing.Point(40, 374);
            this.lnkRegistro.Size      = new System.Drawing.Size(360, 22);
            this.lnkRegistro.Text      = "No tienes cuenta? Registrate aqui";
            this.lnkRegistro.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lnkRegistro.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.lnkRegistro.LinkColor = System.Drawing.Color.FromArgb(139, 92, 246);
            this.lnkRegistro.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkRegistro_LinkClicked);

            this.Controls.Add(this.picGato);
            this.Controls.Add(this.lblBienvenido);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.tbEmail);
            this.Controls.Add(this.lblPass);
            this.Controls.Add(this.tbPassword);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.lnkRegistro);

            ((System.ComponentModel.ISupportInitialize)(this.picGato)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
