using System.Windows.Forms;
using System.Drawing;

namespace RedSocial
{
    /// <summary>
    /// Utilidades de validacion para controles TextBox.
    /// Similar al validateTextbox.cs del proyecto de referencia.
    /// </summary>
    public static class ValidateTextbox
    {
        // Comprueba si un TextBox esta vacio
        public static bool EsVacio(TextBox tb)
        {
            return string.IsNullOrWhiteSpace(tb.Text);
        }

        // Valida que el texto tenga una longitud minima
        public static bool LongitudMinima(TextBox tb, int min)
        {
            return tb.Text.Trim().Length >= min;
        }

        // Valida formato email basico
        public static bool EsEmail(TextBox tb)
        {
            return tb.Text.Contains("@") && tb.Text.Contains(".");
        }

        // Marca el TextBox en rojo si hay error
        public static void MarcarError(TextBox tb)
        {
            tb.BackColor = Color.FromArgb(255, 230, 230);
        }

        // Restaura el color normal
        public static void MarcarOk(TextBox tb)
        {
            tb.BackColor = Color.FromArgb(250, 245, 255);
        }

        // Valida y marca automaticamente - devuelve true si es valido
        public static bool ValidarRequerido(TextBox tb, Label lblError, string mensaje)
        {
            if (EsVacio(tb))
            {
                MarcarError(tb);
                lblError.Text = mensaje;
                lblError.Visible = true;
                return false;
            }
            MarcarOk(tb);
            return true;
        }
    }
}
