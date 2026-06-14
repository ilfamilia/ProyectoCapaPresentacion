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
                expresionActual += numero;
                txtPantalla.Text = expresionActual;
            }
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
    }
}
