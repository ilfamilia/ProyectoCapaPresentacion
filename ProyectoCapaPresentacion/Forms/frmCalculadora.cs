using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoCapaPresentacion.Forms
{
    public partial class frmCalculadora : Form
    {

        private string expresionActual = "";
        private bool resultadoMostrado = false;

        public frmCalculadora()
        {
            InitializeComponent();
        }

        private void AgregarNumero(string numero)
        {
            if (txtPantalla.Text == "0" || txtPantalla.Text == "Error" || resultadoMostrado)
            {
                expresionActual = numero;
                txtPantalla.Text = expresionActual;
                resultadoMostrado = false;
            }
            else
            {
                if (expresionActual.EndsWith(")"))
                {
                    expresionActual += "*";
                }

                expresionActual += numero;
                txtPantalla.Text = expresionActual;
            }
        }

        private void AgregarPuntoDecimal()
        {
            if (txtPantalla.Text == "Error" || resultadoMostrado)
            {
                expresionActual = "0.";
                txtPantalla.Text = expresionActual;
                resultadoMostrado = false;
                return;
            }

            if (expresionActual == "")
            {
                expresionActual = "0.";
                txtPantalla.Text = expresionActual;
                return;
            }

            string ultimoCaracter = expresionActual.Substring(expresionActual.Length - 1);

            if (ultimoCaracter == "+" || ultimoCaracter == "-" || ultimoCaracter == "*" || ultimoCaracter == "/")
            {
                expresionActual += "0.";
                txtPantalla.Text = expresionActual;
                return;
            }

            string ultimoNumero = ObtenerUltimoNumero();

            if (!ultimoNumero.Contains("."))
            {
                expresionActual += ".";
                txtPantalla.Text = expresionActual;
            }
        }

        private string ObtenerUltimoNumero()
        {
            int posicion = expresionActual.Length - 1;

            while (posicion >= 0)
            {
                string caracter = expresionActual.Substring(posicion, 1);

                if (caracter == "+" || caracter == "-" || caracter == "*" || caracter == "/")
                {
                    break;
                }

                posicion--;
            }

            return expresionActual.Substring(posicion + 1);
        }

        private void CambiarSignoUltimoNumero()
        {
            if (txtPantalla.Text == "Error" || expresionActual == "")
            {
                return;
            }

            if (resultadoMostrado)
            {
                if (expresionActual.StartsWith("-"))
                {
                    expresionActual = expresionActual.Substring(1);
                }
                else if (expresionActual.StartsWith("(-") && expresionActual.EndsWith(")"))
                {
                    expresionActual = expresionActual.Replace("(-", "").Replace(")", "");
                }
                else
                {
                    expresionActual = "(-" + expresionActual + ")";
                }

                txtPantalla.Text = expresionActual;
                return;
            }

            string ultimoCaracter = expresionActual.Substring(expresionActual.Length - 1);

            if (ultimoCaracter == "+" || ultimoCaracter == "-" || ultimoCaracter == "*" || ultimoCaracter == "/")
            {
                return;
            }

            string ultimoNumero = ObtenerUltimoNumero();

            if (ultimoNumero == "")
            {
                return;
            }

            int posicionInicio = expresionActual.Length - ultimoNumero.Length;

            if (posicionInicio >= 2 &&
                expresionActual.Substring(posicionInicio - 2, 2) == "(-" &&
                expresionActual.EndsWith(")"))
            {
                expresionActual = expresionActual.Substring(0, posicionInicio - 2) + ultimoNumero;
                expresionActual = expresionActual.Substring(0, expresionActual.Length - 1);
            }
            else
            {
                expresionActual = expresionActual.Substring(0, posicionInicio) + "(-" + ultimoNumero + ")";
            }

            txtPantalla.Text = expresionActual;
        }

        private void AgregarOperador(string operador)
        {
            if (txtPantalla.Text == "Error")
            {
                return;
            }

            if (resultadoMostrado)
            {
                expresionActual = txtPantalla.Text;
                resultadoMostrado = false;
            }

            if (expresionActual == "")
            {
                return;
            }

            string ultimoCaracter = expresionActual.Substring(expresionActual.Length - 1);

            if (ultimoCaracter == "+" || ultimoCaracter == "-" || ultimoCaracter == "*" || ultimoCaracter == "/")
            {
                expresionActual = expresionActual.Substring(0, expresionActual.Length - 1) + operador;
            }
            else
            {
                expresionActual += operador;
            }

            txtPantalla.Text = expresionActual;
        }

        private void AplicarPorcentaje()
        {
            if (txtPantalla.Text == "Error" || expresionActual == "")
            {
                return;
            }

            string ultimoCaracter = expresionActual.Substring(expresionActual.Length - 1);

            if (ultimoCaracter == "+" || ultimoCaracter == "-" || ultimoCaracter == "*" || ultimoCaracter == "/")
            {
                return;
            }

            string ultimoNumero = ObtenerUltimoNumero();

            if (ultimoNumero == "")
            {
                return;
            }

            int posicionInicioUltimoNumero = expresionActual.Length - ultimoNumero.Length;

            string expresionAntesDelNumero = expresionActual.Substring(0, posicionInicioUltimoNumero);

            if (expresionAntesDelNumero == "")
            {
                expresionActual = "(" + ultimoNumero + "/100)";
            }
            else
            {
                string operadorAnterior = ObtenerUltimoOperador(expresionAntesDelNumero);

                if (operadorAnterior == "+" || operadorAnterior == "-")
                {
                    string numeroBase = ObtenerNumeroBase(expresionAntesDelNumero);

                    if (numeroBase == "")
                    {
                        expresionActual = expresionAntesDelNumero + "(" + ultimoNumero + "/100)";
                    }
                    else
                    {
                        expresionActual = expresionAntesDelNumero + "(" + numeroBase + "*" + ultimoNumero + "/100)";
                    }
                }
                else
                {
                    expresionActual = expresionAntesDelNumero + "(" + ultimoNumero + "/100)";
                }
            }

            txtPantalla.Text = expresionActual;
        }

        private string ObtenerUltimoOperador(string texto)
        {
            for (int i = texto.Length - 1; i >= 0; i--)
            {
                string caracter = texto.Substring(i, 1);

                if (caracter == "+" || caracter == "-" || caracter == "*" || caracter == "/")
                {
                    return caracter;
                }
            }

            return "";
        }

        private string ObtenerNumeroBase(string texto)
        {
            if (texto.EndsWith("+") || texto.EndsWith("-") || texto.EndsWith("*") || texto.EndsWith("/"))
            {
                texto = texto.Substring(0, texto.Length - 1);
            }

            int posicion = texto.Length - 1;

            while (posicion >= 0)
            {
                string caracter = texto.Substring(posicion, 1);

                if (caracter == "+" || caracter == "-" || caracter == "*" || caracter == "/")
                {
                    break;
                }

                posicion--;
            }

            return texto.Substring(posicion + 1);
        }

        private void btnCero_Click(object sender, EventArgs e)
        {
            AgregarNumero("0");
        }

        private void btnUno_Click(object sender, EventArgs e)
        {
            AgregarNumero("1");
        }

        private void btnDos_Click(object sender, EventArgs e)
        {
            AgregarNumero("2");
        }

        private void btnTres_Click(object sender, EventArgs e)
        {
            AgregarNumero("3");
        }

        private void btnCuatro_Click(object sender, EventArgs e)
        {
            AgregarNumero("4");
        }

        private void btnCinco_Click(object sender, EventArgs e)
        {
            AgregarNumero("5");
        }

        private void btnSeis_Click(object sender, EventArgs e)
        {
            AgregarNumero("6");
        }

        private void btnSiete_Click(object sender, EventArgs e)
        {
            AgregarNumero("7");
        }

        private void btnOcho_Click(object sender, EventArgs e)
        {
            AgregarNumero("8");
        }

        private void btnNueve_Click(object sender, EventArgs e)
        {
            AgregarNumero("9");
        }

        private void btnCero_Click_1(object sender, EventArgs e)
        {
            AgregarNumero("0");
        }

        private void btnSumar_Click(object sender, EventArgs e)
        {
            AgregarOperador("+");
        }

        private void btnRestar_Click(object sender, EventArgs e)
        {
            AgregarOperador("-");
        }

        private void btnMultiplicar_Click(object sender, EventArgs e)
        {
            AgregarOperador("*");
        }

        private void btnDividir_Click(object sender, EventArgs e)
        {
            AgregarOperador("/");
        }

        private void btnIgual_Click(object sender, EventArgs e)
        {
            try
            {
                if (expresionActual == "")
                {
                    return;
                }

                string ultimoCaracter = expresionActual.Substring(expresionActual.Length - 1);

                if (ultimoCaracter == "+" || ultimoCaracter == "-" || ultimoCaracter == "*" || ultimoCaracter == "/")
                {
                    return;
                }

                if (expresionActual.Contains("/0"))
                {
                    txtPantalla.Text = "Error";
                    expresionActual = "";
                    resultadoMostrado = true;
                    return;
                }

                DataTable tabla = new DataTable();
                object resultado = tabla.Compute(expresionActual, "");

                txtPantalla.Text = resultado.ToString();
                expresionActual = txtPantalla.Text;
                resultadoMostrado = true;
            }
            catch
            {
                txtPantalla.Text = "Error";
                expresionActual = "";
                resultadoMostrado = true;
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtPantalla.Text = "0";
            expresionActual = "";
            resultadoMostrado = false;
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (txtPantalla.Text == "Error" || resultadoMostrado)
            {
                txtPantalla.Text = "0";
                expresionActual = "";
                resultadoMostrado = false;
                return;
            }

            if (expresionActual.Length > 0)
            {
                expresionActual = expresionActual.Substring(0, expresionActual.Length - 1);
            }

            if (expresionActual == "")
            {
                txtPantalla.Text = "0";
            }
            else
            {
                txtPantalla.Text = expresionActual;
            }
        }

        private void btnPunto_Click(object sender, EventArgs e)
        {
            AgregarPuntoDecimal();
        }

        private void btnCambiarSigno_Click(object sender, EventArgs e)
        {
            CambiarSignoUltimoNumero();
        }

        private void btnPorcentaje_Click(object sender, EventArgs e)
        {
            AplicarPorcentaje();
        }

        private void frmCalculadora_Load(object sender, EventArgs e)
        {
            this.ActiveControl = null;
        }

        private void frmCalculadora_Shown(object sender, EventArgs e)
        {
            btnLimpiar.Focus();
        }
    }
}
