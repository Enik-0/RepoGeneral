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
    public partial class FrmAlumno : Form
    {
        Alumno alumnoFormulario;
        public FrmAlumno()
        {
            InitializeComponent();
        }

        public FrmAlumno(Alumno unAlumno)
        {
            InitializeComponent();

            alumnoFormulario = unAlumno;
            txtApellido.Text = alumnoFormulario.Apellido;
            txtNombre.Text = alumnoFormulario.Nombre;
            txtLegajo.Text = alumnoFormulario.Legajo.ToString();
            txtNota.Text = alumnoFormulario.Nota.ToString();
            txtLegajo.Enabled = false;
        }

        public Alumno AlumnoFormulario
        {
            get
            {
                return alumnoFormulario;
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {

            int legajo = int.Parse(txtLegajo.Text);
            string nombre = txtNombre.Text;
            string apellido = txtApellido.Text;
            float nota = float.Parse(txtNota.Text);

            if(alumnoFormulario == null)
            {
                alumnoFormulario = new Alumno(legajo, nombre, apellido, nota);
            }
            else
            {
                alumnoFormulario.Nombre = nombre;
                alumnoFormulario.Apellido = apellido;
                alumnoFormulario.Nota = nota;
            }

            this.DialogResult = DialogResult.OK;

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;

        }
    }
}
