using System;
using System.Drawing;
using System.Windows.Forms;

namespace DiseñadorDeFormularios
{
    public class FormCalculadora : Form
    {
        TextBox txtNum1, txtNum2;
        Button btnSumar, btnRestar, btnMultiplicar, btnDividir;
        Label lblResultado;

        public FormCalculadora()
        {
            this.Text = "Calculadora 4 Operaciones";
            this.Size = new Size(420, 240);
            this.StartPosition = FormStartPosition.CenterParent;

            Label lbl1 = new Label() { Text = "Número 1:", Location = new Point(20, 20), AutoSize = true };
            txtNum1 = new TextBox() { Location = new Point(100, 18), Width = 280 };

            Label lbl2 = new Label() { Text = "Número 2:", Location = new Point(20, 60), AutoSize = true };
            txtNum2 = new TextBox() { Location = new Point(100, 58), Width = 280 };

            btnSumar = new Button() { Text = "Sumar", Location = new Point(20, 100), Size = new Size(90, 30) };
            btnSumar.Click += (s, e) => Operar("+");

            btnRestar = new Button() { Text = "Restar", Location = new Point(125, 100), Size = new Size(90, 30) };
            btnRestar.Click += (s, e) => Operar("-");

            btnMultiplicar = new Button() { Text = "Multiplicar", Location = new Point(230, 100), Size = new Size(90, 30) };
            btnMultiplicar.Click += (s, e) => Operar("*");

            btnDividir = new Button() { Text = "Dividir", Location = new Point(335, 100), Size = new Size(90, 30) };
            btnDividir.Click += (s, e) => Operar("/");

            lblResultado = new Label() { Text = "Resultado:", Location = new Point(20, 150), AutoSize = true };

            this.Controls.Add(lbl1);
            this.Controls.Add(txtNum1);
            this.Controls.Add(lbl2);
            this.Controls.Add(txtNum2);
            this.Controls.Add(btnSumar);
            this.Controls.Add(btnRestar);
            this.Controls.Add(btnMultiplicar);
            this.Controls.Add(btnDividir);
            this.Controls.Add(lblResultado);
        }

        private void Operar(string operacion)
        {
            double n1, n2;
            if (!double.TryParse(txtNum1.Text, out n1) || !double.TryParse(txtNum2.Text, out n2))
            {
                MessageBox.Show("Debe ingresar números válidos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (operacion == "/" && n2 == 0)
            {
                MessageBox.Show("No se puede dividir entre cero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double resultado = 0;
            if (operacion == "+") resultado = n1 + n2;
            else if (operacion == "-") resultado = n1 - n2;
            else if (operacion == "*") resultado = n1 * n2;
            else if (operacion == "/") resultado = n1 / n2;

            lblResultado.Text = "Resultado: " + resultado.ToString();
        }
    }
}
