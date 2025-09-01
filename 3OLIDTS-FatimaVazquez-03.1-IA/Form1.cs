using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3OLIDTS_FatimaVazquez_03._1_IA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(tbCelcius.Text))
                {
                    // Conversión desde Celsius
                    if (float.TryParse(tbCelcius.Text, out float ce))
                    {
                        float fa = (ce * 9f / 5f) + 32f;
                        float ke = ce + 273.15f;

                        tbFahrenhait.Text = fa.ToString("0.00");
                        tbKelvin.Text = ke.ToString("0.00");
                    }
                    else
                        MessageBox.Show("Valor no válido en Celsius.");
                }
                else if (!string.IsNullOrWhiteSpace(tbFahrenhait.Text))
                {
                    // Conversión desde Fahrenheit
                    if (float.TryParse(tbFahrenhait.Text, out float fa))
                    {
                        float ce = (fa - 32f) * 5f / 9f;
                        float ke = ce + 273.15f;

                        tbCelcius.Text = ce.ToString("0.00");
                        tbKelvin.Text = ke.ToString("0.00");
                    }
                    else
                        MessageBox.Show("Valor no válido en Fahrenheit.");
                }
                else if (!string.IsNullOrWhiteSpace(tbKelvin.Text))
                {
                    // Conversión desde Kelvin
                    if (float.TryParse(tbKelvin.Text, out float ke))
                    {
                        float ce = ke - 273.15f;
                        float fa = (ce * 9f / 5f) + 32f;

                        tbCelcius.Text = ce.ToString("0.00");
                        tbFahrenhait.Text = fa.ToString("0.00");
                    }
                    else
                        MessageBox.Show("Valor no válido en Kelvin.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado: " + ex.Message);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            tbCelcius.Text = "0.0";
            tbFahrenhait.Text = "0.0";
            tbKelvin.Text = "0.0";  
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
