using ProyectoCapaPresentacion.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoCapaPresentacion
{
    public partial class frmMenuPrincipal : Form
    {
        public frmMenuPrincipal()
        {
            InitializeComponent();
        }

        private void frmMenuPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void btnEditorTexto_Click(object sender, EventArgs e)
        {
            frmEditorTexto editorTexto = new frmEditorTexto();
            editorTexto.ShowDialog();
        }

        private void btnPaint_Click(object sender, EventArgs e)
        {
            frmPaint paint = new frmPaint();
            paint.ShowDialog();
        }

        private void btnCalculadora_Click(object sender, EventArgs e)
        {
            frmCalculadora calculadora = new frmCalculadora();
            calculadora.ShowDialog();
        }
    }
}
