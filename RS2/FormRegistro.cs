using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RedSocial
{
    public partial class FormRegistro : Form
    {
        public FormRegistro()
        {
            InitializeComponent();
            this.Text            = "Red Social - Crear cuenta";
            this.Size            = new Size(440, 600);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.BackColor = Color.FromArgb(243, 232, 255);
            this.Opacity   = 0;

            FondoAnimado fondo = new FondoAnimado();
            this.Controls.Add(fondo);
            fondo.SendToBack();
            Timer t = new Timer { Interval=15 };
            t.Tick += (s,e) => { if (this.Opacity<1) this.Opacity+=0.07; else t.Stop(); };
            t.Start();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;
            bool ok = true;

            if (!ValidateTextbox.ValidarRequerido(tbUsername, lblError, "El usuario es obligatorio")) ok = false;
            else if (!ValidateTextbox.LongitudMinima(tbUsername, 3)) { ValidateTextbox.MarcarError(tbUsername); lblError.Text="Usuario debe tener al menos 3 caracteres"; lblError.Visible=true; ok=false; }

            if (ok && !ValidateTextbox.ValidarRequerido(tbEmail, lblError, "El email es obligatorio")) ok = false;
            else if (ok && !ValidateTextbox.EsEmail(tbEmail)) { ValidateTextbox.MarcarError(tbEmail); lblError.Text="Email no valido"; lblError.Visible=true; ok=false; }

            if (ok && !ValidateTextbox.ValidarRequerido(tbPassword, lblError, "La contrasena es obligatoria")) ok = false;
            else if (ok && !ValidateTextbox.LongitudMinima(tbPassword, 6)) { ValidateTextbox.MarcarError(tbPassword); lblError.Text="Contrasena debe tener al menos 6 caracteres"; lblError.Visible=true; ok=false; }

            if (!ok) return;

            string error;
            if (DataStore.Registrar(tbUsername.Text.Trim(), tbEmail.Text.Trim(), tbPassword.Text, out error))
            {
                MessageBox.Show("Cuenta creada correctamente!\nAhora puedes iniciar sesion.", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                lblError.Text    = error;
                lblError.Visible = true;
            }
        }

        private void lnkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) { this.Close(); }

        private void tbUsername_TextChanged(object sender, EventArgs e) { ValidateTextbox.MarcarOk(tbUsername); lblError.Visible=false; }
        private void tbEmail_TextChanged(object sender, EventArgs e)    { ValidateTextbox.MarcarOk(tbEmail);    lblError.Visible=false; }
        private void tbPassword_TextChanged(object sender, EventArgs e) { ValidateTextbox.MarcarOk(tbPassword); lblError.Visible=false; }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            Rectangle rHeader = new Rectangle(0, 0, this.Width, 160);
            using (LinearGradientBrush b = new LinearGradientBrush(rHeader, Color.FromArgb(124,58,237), Color.FromArgb(236,72,153), 135f))
                g.FillRectangle(b, rHeader);
            using (Font f = new Font("Segoe UI", 20, FontStyle.Bold))
            using (StringFormat sf = new StringFormat { Alignment=StringAlignment.Center })
                g.DrawString("Crear cuenta", f, Brushes.White, new RectangleF(0,50,this.Width,46), sf);
            using (Font f = new Font("Segoe UI", 10))
            using (StringFormat sf = new StringFormat { Alignment=StringAlignment.Center })
                g.DrawString("Unete a la comunidad!", f, new SolidBrush(Color.FromArgb(210,255,255,255)), new RectangleF(0,104,this.Width,28), sf);
        }
    }
}
