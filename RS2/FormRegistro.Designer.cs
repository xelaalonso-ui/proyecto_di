namespace RedSocial
{
    partial class FormRegistro
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.TextBox    tbUsername;
        private System.Windows.Forms.TextBox    tbEmail;
        private System.Windows.Forms.TextBox    tbPassword;
        private System.Windows.Forms.Button     btnRegistrar;
        private System.Windows.Forms.Label      lblError;
        private System.Windows.Forms.LinkLabel  lnkLogin;
        private System.Windows.Forms.Label      lblUser;
        private System.Windows.Forms.Label      lblEmail;
        private System.Windows.Forms.Label      lblPass;

        private void InitializeComponent()
        {
            this.tbUsername   = new System.Windows.Forms.TextBox();
            this.tbEmail      = new System.Windows.Forms.TextBox();
            this.tbPassword   = new System.Windows.Forms.TextBox();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.lblError     = new System.Windows.Forms.Label();
            this.lnkLogin     = new System.Windows.Forms.LinkLabel();
            this.lblUser      = new System.Windows.Forms.Label();
            this.lblEmail     = new System.Windows.Forms.Label();
            this.lblPass      = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.lblUser.AutoSize  = false;
            this.lblUser.Location  = new System.Drawing.Point(40, 178);
            this.lblUser.Size      = new System.Drawing.Size(360, 18);
            this.lblUser.Text      = "Usuario";
            this.lblUser.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(107, 79, 160);
            this.lblUser.BackColor = System.Drawing.Color.Transparent;

            this.tbUsername.Location    = new System.Drawing.Point(40, 198);
            this.tbUsername.Size        = new System.Drawing.Size(360, 34);
            this.tbUsername.Font        = new System.Drawing.Font("Segoe UI", 10F);
            this.tbUsername.BackColor   = System.Drawing.Color.FromArgb(250, 245, 255);
            this.tbUsername.ForeColor   = System.Drawing.Color.FromArgb(31, 10, 60);
            this.tbUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbUsername.TextChanged += new System.EventHandler(this.tbUsername_TextChanged);

            this.lblEmail.AutoSize  = false;
            this.lblEmail.Location  = new System.Drawing.Point(40, 242);
            this.lblEmail.Size      = new System.Drawing.Size(360, 18);
            this.lblEmail.Text      = "Email";
            this.lblEmail.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(107, 79, 160);
            this.lblEmail.BackColor = System.Drawing.Color.Transparent;

            this.tbEmail.Location    = new System.Drawing.Point(40, 262);
            this.tbEmail.Size        = new System.Drawing.Size(360, 34);
            this.tbEmail.Font        = new System.Drawing.Font("Segoe UI", 10F);
            this.tbEmail.BackColor   = System.Drawing.Color.FromArgb(250, 245, 255);
            this.tbEmail.ForeColor   = System.Drawing.Color.FromArgb(31, 10, 60);
            this.tbEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbEmail.TextChanged += new System.EventHandler(this.tbEmail_TextChanged);

            this.lblPass.AutoSize  = false;
            this.lblPass.Location  = new System.Drawing.Point(40, 306);
            this.lblPass.Size      = new System.Drawing.Size(360, 18);
            this.lblPass.Text      = "Contrasena";
            this.lblPass.Font      = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPass.ForeColor = System.Drawing.Color.FromArgb(107, 79, 160);
            this.lblPass.BackColor = System.Drawing.Color.Transparent;

            this.tbPassword.Location     = new System.Drawing.Point(40, 326);
            this.tbPassword.Size         = new System.Drawing.Size(360, 34);
            this.tbPassword.Font         = new System.Drawing.Font("Segoe UI", 10F);
            this.tbPassword.BackColor    = System.Drawing.Color.FromArgb(250, 245, 255);
            this.tbPassword.ForeColor    = System.Drawing.Color.FromArgb(31, 10, 60);
            this.tbPassword.BorderStyle  = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tbPassword.PasswordChar = '*';
            this.tbPassword.TextChanged += new System.EventHandler(this.tbPassword_TextChanged);

            this.lblError.AutoSize  = false;
            this.lblError.Location  = new System.Drawing.Point(40, 370);
            this.lblError.Size      = new System.Drawing.Size(360, 20);
            this.lblError.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(239, 68, 68);
            this.lblError.BackColor = System.Drawing.Color.Transparent;
            this.lblError.Visible   = false;

            this.btnRegistrar.Text      = "Crear mi cuenta";
            this.btnRegistrar.Location  = new System.Drawing.Point(40, 400);
            this.btnRegistrar.Size      = new System.Drawing.Size(360, 46);
            this.btnRegistrar.Font      = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRegistrar.BackColor = System.Drawing.Color.FromArgb(139, 92, 246);
            this.btnRegistrar.ForeColor = System.Drawing.Color.White;
            this.btnRegistrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistrar.FlatAppearance.BorderSize = 0;
            this.btnRegistrar.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnRegistrar.Click    += new System.EventHandler(this.btnRegistrar_Click);

            this.lnkLogin.AutoSize  = false;
            this.lnkLogin.Location  = new System.Drawing.Point(40, 460);
            this.lnkLogin.Size      = new System.Drawing.Size(360, 22);
            this.lnkLogin.Text      = "Ya tienes cuenta? Inicia sesion";
            this.lnkLogin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lnkLogin.Font      = new System.Drawing.Font("Segoe UI", 9F);
            this.lnkLogin.LinkColor = System.Drawing.Color.FromArgb(139, 92, 246);
            this.lnkLogin.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkLogin_LinkClicked);

            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.tbUsername);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.tbEmail);
            this.Controls.Add(this.lblPass);
            this.Controls.Add(this.tbPassword);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.btnRegistrar);
            this.Controls.Add(this.lnkLogin);

            this.ResumeLayout(false);
        }
    }
}
