using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculadora
{
    public partial class Form1 : Form
    {
        double numero1 = 0;
        double numero2 = 0;
        string operacion = "";
        bool operacionEnCurso = false;
        public Form1()
        {
            InitializeComponent();
        }

        // Convierte el texto de la pantalla a double, aceptando ',' o '.'
        private bool TryParsePantalla(out double valor)
        {
            valor = 0;
            if (string.IsNullOrWhiteSpace(txtResultado.Text))
                return false;

            // Normalizar coma a punto para evitar problemas culturales
            string raw = txtResultado.Text.Trim().Replace(',', '.');

            return double.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out valor);
        }

        private void AgregarNumero(string digito)
        {
            if(operacionEnCurso)
            {
                txtResultado.Clear();
                operacionEnCurso = false;
            }

            // Evitar ceros a la izquierda innecesarios
            if (txtResultado.Text == "0")
                txtResultado.Text = digito;
            else
                txtResultado.Text += digito;
        }

        private void GuardarOperacion(string op)
        {
            if (TryParsePantalla(out numero1))
            {
                operacion = op;
                operacionEnCurso = true;
            }
            else
            {
                // si no hay número, asumimos 0 como primer operando
                numero1 = 0;
                operacion = op;
                operacionEnCurso = true;
            }
        }

        private void EjecutarOperacion()
        {
            if (!TryParsePantalla(out numero2)) return;

            double resultado = 0;

            switch (operacion)
            {
                case "+":
                    resultado = numero1 + numero2;
                    break;
                case "-":
                    resultado = numero1 - numero2;
                    break;
                case "*":
                    resultado = numero1 * numero2;
                    break;
                case "/":
                    if (numero2 == 0)
                    {
                        txtResultado.Text = "Error";
                        operacion = "";
                        return;
                    }
                    resultado = numero1 / numero2;
                    break;
                default:
                    // si no había operación definida, no hacemos nada
                    return;
            }

            // Mostrar resultado con la cultura actual (reemplazamos '.' por ',' si la cultura lo usa)
            txtResultado.Text = resultado.ToString(CultureInfo.InvariantCulture).Replace('.', ',');
            // Preparar para seguir operando con el resultado
            numero1 = resultado;
            operacion = "";
            operacionEnCurso = true; // si el usuario presiona un número, empezará a escribir un nuevo número
        }

        // -------- Botones 0..9 ----------
        private void btnCero_Click(object sender, EventArgs e) => AgregarNumero("0");
        private void btnUno_Click(object sender, EventArgs e) => AgregarNumero("1");
        private void btnDos_Click(object sender, EventArgs e) => AgregarNumero("2");
        private void btnTres_Click(object sender, EventArgs e) => AgregarNumero("3");
        private void btnCuatro_Click(object sender, EventArgs e) => AgregarNumero("4");
        private void btnCinco_Click(object sender, EventArgs e) => AgregarNumero("5");
        private void btnSeis_Click(object sender, EventArgs e) => AgregarNumero("6");
        private void btnSiete_Click(object sender, EventArgs e) => AgregarNumero("7");
        private void btnOcho_Click(object sender, EventArgs e) => AgregarNumero("8");
        private void btnNueve_Click(object sender, EventArgs e) => AgregarNumero("9");

        // Punto decimal
        private void btnPunto_Click(object sender, EventArgs e)
        {
            if (operacionEnCurso)
            {
                txtResultado.Clear();
                operacionEnCurso = false;
            }

            if (string.IsNullOrEmpty(txtResultado.Text))
                txtResultado.Text = "0,"; // usamos coma visualmente (se convertirá al parsear)
            else if (!txtResultado.Text.Contains(",") && !txtResultado.Text.Contains("."))
                txtResultado.Text += ",";
        }

        // Limpiar todo
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtResultado.Clear();
            numero1 = 0;
            numero2 = 0;
            operacion = "";
            operacionEnCurso = false;
        }

        // Operaciones
        private void btnSumar_Click(object sender, EventArgs e) => GuardarOperacion("+");
        private void btnRestar_Click(object sender, EventArgs e) => GuardarOperacion("-");
        private void btnMultiplicar_Click(object sender, EventArgs e) => GuardarOperacion("*");
        private void btnDividir_Click(object sender, EventArgs e) => GuardarOperacion("/");

        // Igual
        private void btnIgual_Click(object sender, EventArgs e) => EjecutarOperacion();
 
    }
}
