using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio1_PlanillaTurnos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private double[] LeerSueldos(TextBox[] cajas)
        {
            double[] sueldos = new double[cajas.Length];

            for (int i = 0; i < cajas.Length; i++)
            {
                sueldos[i] = double.Parse(cajas[i].Text);
            }

            return sueldos;
        }

        private double CalcularTotal(double[] datos)
        {
            double total = 0;

            for (int i = 0; i < datos.Length; i++)
            {
                total = total + datos[i];
            }

            return total;
        }

        private void OrdenarBurbuja(double[] datos)
        {
            for (int i = 0; i < datos.Length - 1; i++)
            {
                for (int j = 0; j < datos.Length - 1 - i; j++)
                {
                    if (datos[j] > datos[j + 1])
                    {
                        double auxiliar = datos[j];
                        datos[j] = datos[j + 1];
                        datos[j + 1] = auxiliar;
                    }
                }
            }
        }
        private void MostrarArreglo(string nombreTurno, double[] datos)
        {
            string linea = nombreTurno + ": ";

            for (int i = 0; i < datos.Length; i++)
            {
                linea += $"S/{datos[i]:F2} ";
            }

            lstResultados.Items.Add(linea);
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox9_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox8_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox11_Enter(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter_1(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            //Carga valores de ejemplo para probar rápidamente
            // Datos del turno mañana
            txbM1.Text = "1500";
            txbM2.Text = "1200";
            txbM3.Text = "1000";

            // Datos del turno tarde
            txbT1.Text = "1100";
            txbT2.Text = "1400";

            // Datos del turno noche
            txbN1.Text = "1000";
            txbN2.Text = "950";

            // Limpiamos resultados anteriores de la pantalla
            lstResultados.Items.Clear();
            lblTurnoMayor.Text = "Turno con mayor gasto: -";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Borra los TextBox, limpia el ListBox y reinicia el Label
            // Limpiamos los TextBox de la Mañana
            txbM1.Clear();
            txbM2.Clear();
            txbM3.Clear();

            // Limpiamos los TextBox de la Tarde
            txbT1.Clear();
            txbT2.Clear();

            // Limpiamos los TextBox de la Noche
            txbN1.Clear();
            txbN2.Clear();

            // Limpiamos resultados de la pantalla
            lstResultados.Items.Clear();

            // Reiniciamos el texto del Label
            lblTurnoMayor.Text = "Turno con mayor gasto: -";

            // Enviamos el foco al primer TextBox
            txbM1.Focus();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // Lee los sueldos, calcula totales, identifica el mayor gasto, ordena y muestra resultados
            try
            {
                // Limpiamos resultados anteriores
                lstResultados.Items.Clear();

                // 1. Leemos los sueldos de cada turno asignando los TextBox correspondientes
                double[] manana = LeerSueldos(new TextBox[] { txbM1, txbM2, txbM3 });
                double[] tarde = LeerSueldos(new TextBox[] { txbT1, txbT2 });
                double[] noche = LeerSueldos(new TextBox[] { txbN1, txbN2 });

                // 2. Calculamos el total de cada turno
                double totalManana = CalcularTotal(manana);
                double totalTarde = CalcularTotal(tarde);
                double totalNoche = CalcularTotal(noche);

                // 3. Mostramos los totales en el ListBox
                lstResultados.Items.Add("=== TOTALES POR TURNO ===");
                lstResultados.Items.Add($"Mañana: S/{totalManana:F2}");
                lstResultados.Items.Add($"Tarde:  S/{totalTarde:F2}");
                lstResultados.Items.Add($"Noche:  S/{totalNoche:F2}");

                // 4. Identificamos el turno con mayor gasto
                string turnoMayor = "Mañana";
                double mayorGasto = totalManana;

                if (totalTarde > mayorGasto)
                {
                    mayorGasto = totalTarde;
                    turnoMayor = "Tarde";
                }

                if (totalNoche > mayorGasto)
                {
                    mayorGasto = totalNoche;
                    turnoMayor = "Noche";
                }

                // Mostramos el turno con mayor gasto en el Label inferior
                lblTurnoMayor.Text = $"Turno con mayor gasto: {turnoMayor} (S/{mayorGasto:F2})";

                // 5. Ordenamos los sueldos de cada turno
                OrdenarBurbuja(manana);
                OrdenarBurbuja(tarde);
                OrdenarBurbuja(noche);

                // 6. Mostramos los sueldos ordenados en el ListBox
                lstResultados.Items.Add("");
                lstResultados.Items.Add("=== SUELDOS ORDENADOS DE MENOR A MAYOR ===");
                MostrarArreglo("Mañana", manana);
                MostrarArreglo("Tarde", tarde);
                MostrarArreglo("Noche", noche);
            }
            catch (FormatException)
            {
                MessageBox.Show("Ingrese solo números válidos en los sueldos.", "Dato no válido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lstResultados_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
