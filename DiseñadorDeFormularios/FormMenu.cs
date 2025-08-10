using System;
using System.Drawing;
using System.Windows.Forms;

namespace DiseñadorDeFormularios
{
    public class FormMenu : Form
    {
        Button btnHola, btnConversor, btnCalculadora;

        public FormMenu()
        {
            this.Text = "Menú Principal - DiseñoFormularios";
            this.Size = new Size(360, 260);
            this.StartPosition = FormStartPosition.CenterScreen;

            btnHola = new Button();
            btnHola.Text = "Hola Mundo Mejorado";
            btnHola.Size = new Size(240, 30);
            btnHola.Location = new Point(60, 30);
            btnHola.Click += (s, e) => {
                using (var f = new FormHola())
                    f.ShowDialog();
            };

            btnConversor = new Button();
            btnConversor.Text = "Conversor Celsius ↔ Fahrenheit";
            btnConversor.Size = new Size(240, 30);
            btnConversor.Location = new Point(60, 80);
            btnConversor.Click += (s, e) => {
                using (var f = new FormConversor())
                    f.ShowDialog();
            };

            btnCalculadora = new Button();
            btnCalculadora.Text = "Calculadora 4 Operaciones";
            btnCalculadora.Size = new Size(240, 30);
            btnCalculadora.Location = new Point(60, 130);
            btnCalculadora.Click += (s, e) => {
                using (var f = new FormCalculadora())
                    f.ShowDialog();
            };

            this.Controls.Add(btnHola);
            this.Controls.Add(btnConversor);
            this.Controls.Add(btnCalculadora);
        }
    }
}
