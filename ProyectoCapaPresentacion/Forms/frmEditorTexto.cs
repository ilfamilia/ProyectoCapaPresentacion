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
    public partial class frmEditorTexto : Form
    {
        
        private string rutaArchivoActual = "";

        public frmEditorTexto()
        {
            InitializeComponent();
        }

        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ofdArchivo.ShowDialog() == DialogResult.OK)
            {
                rutaArchivoActual = ofdArchivo.FileName;
                txtEditor.Text = System.IO.File.ReadAllText(rutaArchivoActual);
                this.Text = "Editor de Texto - " + System.IO.Path.GetFileName(rutaArchivoActual);
            }
        }

        private void guardarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (rutaArchivoActual == "")
            {
                GuardarComo();
            }
            else
            {
                System.IO.File.WriteAllText(rutaArchivoActual, txtEditor.Text);
                MessageBox.Show("Archivo guardado correctamente.", "Guardar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void guardarComoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GuardarComo();
        }

        private void GuardarComo()
        {
            if (sfdArchivo.ShowDialog() == DialogResult.OK)
            {
                rutaArchivoActual = sfdArchivo.FileName;
                System.IO.File.WriteAllText(rutaArchivoActual, txtEditor.Text);
                this.Text = "Editor de Texto - " + System.IO.Path.GetFileName(rutaArchivoActual);

                MessageBox.Show("Archivo guardado correctamente.", "Guardar como", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtEditor.Clear();
            rutaArchivoActual = "";
            this.Text = "Editor de Texto";
        }
    }
}
