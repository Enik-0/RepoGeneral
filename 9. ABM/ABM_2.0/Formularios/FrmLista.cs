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
        DataAlumno datos;

        public FrmLista()
        {
            InitializeComponent();
        }

        public FrmLista(DataAlumno unDataAlumno) : this()
        {
            datos = unDataAlumno;
            actualizarListBox();
        }

        private void actualizarListBox()
        {
            try
            {
                listaFrm = datos.SeleccionarAlumnos();
            }
            catch (Exception ex)
            {
                listaFrm = new List<Alumno>();
                MessageBox.Show(ex.Message);
            }

            this.listBox1.Items.Clear();
            foreach (Alumno a in listaFrm)
            {
                this.listBox1.Items.Add(a.ToString());
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int indice = listBox1.SelectedIndex;
            bool haySeleccion = indice != -1;

            if (haySeleccion == true)
            {
                Alumno alumnoEliminar = listaFrm[indice];
                string alumno = $"{alumnoEliminar.Apellido}, {alumnoEliminar.Nombre}";

                if (MessageBox.Show($"Quiere eliminar a {alumno}?", "Eliminar", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    try
                    {
                        if (datos.EliminarAlumno(alumnoEliminar.Legajo) == 1)
                        {
                            MessageBox.Show("Alumno eliminado correctamente.");
                        }
                        else
                        {
                            MessageBox.Show("No se pudo eliminar el alumno.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }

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
            bool haySeleccion = indice != -1;

            if (haySeleccion == false)
            {
                MessageBox.Show("Seleccione un alumno para modificar");
                return;
            }

            Alumno alumnoModificar = listaFrm[indice];
            FrmAlumno fAlumno = new FrmAlumno(alumnoModificar);
            bool seModifico = fAlumno.ShowDialog() == DialogResult.OK;

            if (seModifico == true)
            {
                try
                {
                    if (datos.ModificarAlumno(fAlumno.AlumnoFormulario) == 1)
                    {
                        MessageBox.Show("Alumno modificado correctamente.");
                    }
                    else
                    {
                        MessageBox.Show("No se pudo modificar el alumno.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

                actualizarListBox();
            }
        }
    }
}
