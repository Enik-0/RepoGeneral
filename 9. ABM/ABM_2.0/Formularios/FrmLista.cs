using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Clases;
namespace Formularios
{
    public partial class FrmLista : Form
    {
        List<Alumno> listaFrm;
        public FrmLista()
        {
            InitializeComponent();
        }
        public FrmLista(List<Alumno> lista) : this()
        {
            listaFrm = lista;
            actualizarListBox();
        }

        private void actualizarListBox()
        {
            this.listBox1.Items.Clear();
            foreach (Alumno a in listaFrm)
            {
                this.listBox1.Items.Add(a.ToString());
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int indice = listBox1.SelectedIndex;
            Alumno alumnoEliminar = listaFrm[indice];
            string alumno = $"{alumnoEliminar.Apellido}, {alumnoEliminar.Nombre}";
            if (indice != -1)
            {
                if (MessageBox.Show($"¿Quiere eliminar a {alumno}?", "Eliminar", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    listaFrm.RemoveAt(indice);
                    actualizarListBox();
                }
            }
            else
            {
                MessageBox.Show("Seleccione un alumno para eliminar");
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            int indice = listBox1.SelectedIndex;
            Alumno alumnoModificar = listaFrm[indice];
            FrmAlumno fAlumno = new FrmAlumno(alumnoModificar);
            if(fAlumno.ShowDialog() == DialogResult.OK)
            {
                listaFrm[indice] = fAlumno.AlumnoFormulario;
                actualizarListBox();
            }
        }
    }
}
