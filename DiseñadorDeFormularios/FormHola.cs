using System;
using System.Drawing;
using System.Windows.Forms;

namespace DiseñadorDeFormularios
{
    public class FormHola : Form
    {
        Label lblMensaje;
        Button btnSaludo;

        public FormHola()
        {
            this.Text = "Hola Mundo Mejorado";
            this.Size = new Size(320, 200);
            this.StartPosition = FormStartPosition.CenterParent;

            lblMensaje = new Label();
            lblMensaje.Text = "Presiona el botón";
            lblMensaje.AutoSize = true;
            lblMensaje.Location = new Point(30, 30);
            lblMensaje.Font = new Font(lblMensaje.Font.FontFamily, 10);

            btnSaludo = new Button();
            btnSaludo.Text = "Saludar";
            btnSaludo.Size = new Size(80, 28);
            btnSaludo.Location = new Point(30, 70);
            btnSaludo.Click += BtnSaludo_Click;

            this.Controls.Add(lblMensaje);
            this.Controls.Add(btnSaludo);
        }

        private void BtnSaludo_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = "¡Hola, WinForms!";
            btnSaludo.Enabled = false;
        }
    }
}
