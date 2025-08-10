using System;
using System.Drawing;
using System.Windows.Forms;

namespace DiseñadorDeFormularios
{
    public class FormConversor : Form
    {
        TextBox txtTemperatura;
        ComboBox cmbConversion;
        Button btnConvertir;
        Label lblResultado;
        ErrorProvider errorProvider1;

        public FormConversor()
        {
            this.Text = "Conversor Celsius ↔ Fahrenheit";
            this.Size = new Size(380, 220);
            this.StartPosition = FormStartPosition.CenterParent;

            Label lblInstru = new Label()
            {
                Text = "Temperatura:",
                Location = new Point(20, 18),
                AutoSize = true
            };

            txtTemperatura = new TextBox();
            txtTemperatura.Location = new Point(120, 15);
            txtTemperatura.Width = 200;

            Label lblTipo = new Label()
            {
                Text = "Conversión:",
                Location = new Point(20, 55),
                AutoSize = true
            };

            cmbConversion = new ComboBox();
            cmbConversion.Items.Add("Celsius a Fahrenheit");
            cmbConversion.Items.Add("Fahrenheit a Celsius");
            cmbConversion.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbConversion.Location = new Point(120, 50);
            cmbConversion.Width = 200;

            btnConvertir = new Button();
            btnConvertir.Text = "Convertir";
            btnConvertir.Location = new Point(120, 90);
            btnConvertir.Click += BtnConvertir_Click;

            lblResultado = new Label();
            lblResultado.Text = "Resultado:";
            lblResultado.Location = new Point(20, 130);
            lblResultado.AutoSize = true;

            errorProvider1 = new ErrorProvider();
            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            this.Controls.Add(lblInstru);
            this.Controls.Add(txtTemperatura);
            this.Controls.Add(lblTipo);
            this.Controls.Add(cmbConversion);
            this.Controls.Add(btnConvertir);
            this.Controls.Add(lblResultado);
        }

        private void BtnConvertir_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            double temp;
            if (!double.TryParse(txtTemperatura.Text, out temp))
            {
                errorProvider1.SetError(txtTemperatura, "Debe ingresar un número válido");
                lblResultado.Text = "Resultado:";
                return;
            }

            if (cmbConversion.SelectedIndex == 0)
            {
                double f = (temp * 9 / 5) + 32;
                lblResultado.Text = "Resultado: " + f.ToString("0.00") + " °F";
            }
            else if (cmbConversion.SelectedIndex == 1)
            {
                double c = (temp - 32) * 5 / 9;
                lblResultado.Text = "Resultado: " + c.ToString("0.00") + " °C";
            }
            else
            {
                MessageBox.Show("Seleccione un tipo de conversión", "Atención",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
