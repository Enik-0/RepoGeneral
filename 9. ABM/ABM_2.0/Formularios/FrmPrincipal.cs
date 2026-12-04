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
    public partial class FrmPrincipal : Form
    {
        DataAlumno datos;

        public FrmPrincipal()
        {
            InitializeComponent();
            datos = new DataAlumno("localhost", "escuela");
        }

        private void cargarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAlumno nuevoAlumno = new FrmAlumno();
            bool seAcepto = nuevoAlumno.ShowDialog() == DialogResult.OK;

            if (seAcepto == true)
            {
                try
                {
                    int legajo = datos.InsertarAlumno(nuevoAlumno.AlumnoFormulario);
                    bool seInserto = legajo > 0;

                    if (seInserto == true)
                    {
                        MessageBox.Show("Alumno agregado con legajo " + legajo + ".");
                    }
                    else
                    {
                        MessageBox.Show("No se pudo agregar el alumno.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void listarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmLista frmListado = new FrmLista(datos);
            frmListado.ShowDialog();
        }

        private void guardarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                List<Alumno> lista = datos.SeleccionarAlumnos();
                string path = $@"{Environment.GetFolderPath(Environment.SpecialFolder.Desktop)}\registroAlumnos.xml";
                Serializadora.EscribirXML(lista, path);
                MessageBox.Show("Listado guardado en " + path + ".");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                string path = $@"{Environment.GetFolderPath(Environment.SpecialFolder.Desktop)}\registroAlumnos.xml";
                List<Alumno> listaXml = Serializadora.LeerXML(path);
                List<Alumno> listaBase = datos.SeleccionarAlumnos();
                int agregados = 0;

                foreach (Alumno alumnoXml in listaXml)
                {
                    bool existe = false;

                    foreach (Alumno alumnoBase in listaBase)
                    {
                        if (alumnoBase.Nombre == alumnoXml.Nombre &&
                            alumnoBase.Apellido == alumnoXml.Apellido &&
                            alumnoBase.Nota == alumnoXml.Nota)
                        {
                            existe = true;
                        }
                    }

                    if (existe == false)
                    {
                        datos.InsertarAlumno(alumnoXml);
                        agregados++;
                    }
                }

                MessageBox.Show("Alumnos leidos del XML: " + listaXml.Count +
                                "\nAlumnos agregados: " + agregados +
                                "\nAlumnos repetidos: " + (listaXml.Count - agregados));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
