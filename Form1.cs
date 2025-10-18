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
            this.BackColor = Color.WhiteSmoke;
            this.KeyPreview = true;
            this.KeyDown += Form1_KeyDown;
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
            if (operacionEnCurso)
            {
                // No borramos toda la pantalla, sino que seguimos la operación
                operacionEnCurso = false;
            }
            // Si la pantalla está vacía o termina con operador, agregamos espacio
            if (txtResultado.Text.Length > 0 && "+-*/".Contains(txtResultado.Text.Last()))
                txtResultado.Text += " ";
            txtResultado.Text += digito;
        }
        private void GuardarOperacion(string op)
        {
            if (string.IsNullOrEmpty(txtResultado.Text))
                txtResultado.Text = "0";
            // Evitar doble operador
            if (txtResultado.Text.EndsWith(" ") || "+-*/".Contains(txtResultado.Text.Last()))
                txtResultado.Text = txtResultado.Text.TrimEnd();
            txtResultado.Text += " " + op + " ";
            operacionEnCurso = true;
            operacion = op; // guardamos la operación actual
        }
        private void EjecutarOperacion()
        {
            try
            {
                // Dividimos la cadena por espacios: "2 + 3" -> ["2", "+", "3"]
                string[] partes = txtResultado.Text.Split(' ');
                if (partes.Length < 3) return; // no hay operación completa
                // Tomamos el primer y último número
                numero1 = double.Parse(partes[0].Replace(',', '.'), CultureInfo.InvariantCulture);
                numero2 = double.Parse(partes[2].Replace(',', '.'), CultureInfo.InvariantCulture);
                double resultado = 0;
                switch (partes[1])
                {
                    case "+": resultado = numero1 + numero2; break;
                    case "-": resultado = numero1 - numero2; break;
                    case "*": resultado = numero1 * numero2; break;
                    case "/":
                        if (numero2 == 0)
                        {
                            txtResultado.Text = "Error";
                            return;
                        }
                        resultado = numero1 / numero2;
                        break;
                }
                txtResultado.Text = resultado.ToString(CultureInfo.InvariantCulture).Replace('.', ',');
                numero1 = resultado;
                operacionEnCurso = true;
                operacion = "";
            }
            catch
            {
                txtResultado.Text = "Error";
            }
        }
        private void EjecutarBoton(Button btn, Action accion)
        {
            accion.Invoke();        // Ejecuta la acción del botón
            this.ActiveControl = null; // Quita el foco del botón
        }
        //  Botones
        private void btnCero_Click(object sender, EventArgs e) => EjecutarBoton(btnCero, () => AgregarNumero("0"));
        private void btnUno_Click(object sender, EventArgs e) => EjecutarBoton(btnUno, () => AgregarNumero("1"));
        private void btnDos_Click(object sender, EventArgs e) => EjecutarBoton(btnDos, () => AgregarNumero("2"));
        private void btnTres_Click(object sender, EventArgs e) => EjecutarBoton(btnTres, () => AgregarNumero("3"));
        private void btnCuatro_Click(object sender, EventArgs e) => EjecutarBoton(btnCuatro, () => AgregarNumero("4"));
        private void btnCinco_Click(object sender, EventArgs e) => EjecutarBoton(btnCinco, () => AgregarNumero("5"));
        private void btnSeis_Click(object sender, EventArgs e) => EjecutarBoton(btnSeis, () => AgregarNumero("6"));
        private void btnSiete_Click(object sender, EventArgs e) => EjecutarBoton(btnSiete, () => AgregarNumero("7"));
        private void btnOcho_Click(object sender, EventArgs e) => EjecutarBoton(btnOcho, () => AgregarNumero("8"));
        private void btnNueve_Click(object sender, EventArgs e) => EjecutarBoton(btnNueve, () => AgregarNumero("9"));
        // Punto decimal
        private void btnPunto_Click(object sender, EventArgs e)
        {
            // Ejecutamos la lógica normal del punto
            if (operacionEnCurso)
            {
                txtResultado.Clear();
                operacionEnCurso = false;
            }
            string[] partes = txtResultado.Text.Split(' ');
            string ultimoNumero = partes.Length > 0 ? partes[partes.Length - 1] : "";
            // Solo agregamos ',' si el último número no tiene decimal
            if (!ultimoNumero.Contains(",") && !ultimoNumero.Contains("."))
            {
                if (string.IsNullOrEmpty(ultimoNumero))
                    txtResultado.Text += "0,"; // si es vacío, agregamos 0,
                else
                    txtResultado.Text += ",";
            }
            // Quitar foco del botón al terminar
            this.ActiveControl = null;
        }
        // Limpiar todo
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Ejecutamos la lógica normal de limpiar
            txtResultado.Clear();
            numero1 = 0;
            numero2 = 0;
            operacion = "";
            operacionEnCurso = false;
            // Quitar foco del botón al terminar
            this.ActiveControl = null;
        }
        private void btnSumar_Click(object sender, EventArgs e) => EjecutarBoton(btnSumar, () => GuardarOperacion("+"));
        private void btnRestar_Click(object sender, EventArgs e) => EjecutarBoton(btnRestar, () => GuardarOperacion("-"));
        private void btnMultiplicar_Click(object sender, EventArgs e) => EjecutarBoton(btnMultiplicar, () => GuardarOperacion("*"));
        private void btnDividir_Click(object sender, EventArgs e) => EjecutarBoton(btnDividir, () => GuardarOperacion("/"));
        private void btnIgual_Click(object sender, EventArgs e) => EjecutarBoton(btnIgual, () => EjecutarOperacion());
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            // Números
            if ((e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9) ||
                (e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9))
            {
                // Convertimos la tecla a string
                string digito = ((e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9) ?
                                (e.KeyCode - Keys.D0).ToString() :
                                (e.KeyCode - Keys.NumPad0).ToString());
                AgregarNumero(digito);
                return;
            }
            // Operadores
            switch (e.KeyCode)
            {
                case Keys.Add: // teclado numérico +
                    btnSumar.PerformClick();
                    break;
                case Keys.Subtract: // teclado numérico -
                    btnRestar.PerformClick();
                    break;
                case Keys.Multiply:
                    btnMultiplicar.PerformClick();
                    break;
                case Keys.Divide:
                    btnDividir.PerformClick();
                    break;
                // Operadores teclado principal
                case Keys.OemMinus: // -
                    btnRestar.PerformClick();
                    break;
                case Keys.Oemplus: // + (puede necesitar Shift)
                    btnSumar.PerformClick();
                    break;
                case Keys.Enter:
                    btnIgual.PerformClick();
                    break;
                case Keys.Back:
                    if (!string.IsNullOrEmpty(txtResultado.Text))
                        txtResultado.Text = txtResultado.Text.Substring(0, txtResultado.Text.Length - 1);
                    break;
                case Keys.Escape:
                    btnLimpiar.PerformClick();
                    break;
                case Keys.OemPeriod: // punto del teclado principal
                case Keys.Decimal:   // punto del numpad
                    btnPunto.PerformClick();
                    break;
            }
        }
    }
}
