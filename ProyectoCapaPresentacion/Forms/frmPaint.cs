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
    public partial class frmPaint : Form
    {
        public frmPaint()
        {
            InitializeComponent();
        }

        private void btnRojo_Click(object sender, EventArgs e)
        {
            pnlLienzo.BackColor = Color.Red;
        }

        private void btnAzul_Click(object sender, EventArgs e)
        {
            pnlLienzo.BackColor = Color.Blue;
        }

        private void btnVerde_Click(object sender, EventArgs e)
        {
            pnlLienzo.BackColor = Color.Green;
        }

        private void btnAmarillo_Click(object sender, EventArgs e)
        {
            pnlLienzo.BackColor = Color.Yellow;
        }

        private void btnBlanco_Click(object sender, EventArgs e)
        {
            pnlLienzo.BackColor = Color.White;
        }

        private void btnNegro_Click(object sender, EventArgs e)
        {
            pnlLienzo.BackColor = Color.Black;
        }

        private void btnSeleccionarColor_Click(object sender, EventArgs e)
        {
            if (cdgColor.ShowDialog() == DialogResult.OK)
            {
                pnlLienzo.BackColor = cdgColor.Color;
            }
        }
    }
}
