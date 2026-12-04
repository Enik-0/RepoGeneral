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
        bool esModificacion;

        public FrmAlumno()
        {
            InitializeComponent();
            esModificacion = false;
            txtLegajo.Enabled = false;
        }

        public FrmAlumno(Alumno unAlumno) : this()
        {
            esModificacion = true;
            alumnoFormulario = unAlumno;
            txtLegajo.Text = unAlumno.Legajo.ToString();
            txtNombre.Text = unAlumno.Nombre;
            txtApellido.Text = unAlumno.Apellido;
            txtNota.Text = unAlumno.Nota.ToString();
        }

        public Alumno AlumnoFormulario
        {
            get
            {
                return alumnoFormulario;
            }
        }

        private bool TieneSoloEspacios(string texto)
        {
            foreach (char letra in texto)
            {
                if (letra != ' ')
                {
                    return false;
                }
            }

            return true;
        }

        private bool TieneCaracteresInvalidos(string texto)
        {
            string invalidos = "0123456789!@#$%^&*()_+=[]{};:,.<>/\\|~\"?";

            foreach (char letra in texto)
            {
                if (invalidos.Contains(letra.ToString()) == true)
                {
                    return true;
                }
            }

            return false;
        }

        private bool ValidarNombre()
        {
            string nombre = txtNombre.Text;
            bool esValido = true;
            string mensaje = "";

            if (nombre == "" || TieneSoloEspacios(nombre) == true)
            {
                esValido = false;
                mensaje = "El nombre no puede estar vacio.";
            }
            else if (nombre.Length > 50)
            {
                esValido = false;
                mensaje = "El nombre no puede superar los 50 caracteres.";
            }
            else if (TieneCaracteresInvalidos(nombre) == true)
            {
                esValido = false;
                mensaje = "El nombre solo puede contener letras.";
            }

            errorProvider1.SetError(txtNombre, mensaje);
            return esValido;
        }

        private bool ValidarApellido()
        {
            string apellido = txtApellido.Text;
            bool esValido = true;
            string mensaje = "";

            if (apellido == "" || TieneSoloEspacios(apellido) == true)
            {
                esValido = false;
                mensaje = "El apellido no puede estar vacio.";
            }
            else if (apellido.Length > 50)
            {
                esValido = false;
                mensaje = "El apellido no puede superar los 50 caracteres.";
            }
            else if (TieneCaracteresInvalidos(apellido) == true)
            {
                esValido = false;
                mensaje = "El apellido solo puede contener letras.";
            }

            errorProvider1.SetError(txtApellido, mensaje);
            return esValido;
        }

        private bool ValidarNota()
        {
            string texto = txtNota.Text;
            float nota;
            bool esValido = true;
            string mensaje = "";

            if (texto == "" || TieneSoloEspacios(texto) == true)
            {
                esValido = false;
                mensaje = "La nota no puede estar vacia.";
            }
            else
            {
                try
                {
                    nota = float.Parse(texto);

                    if (nota < 1 || nota > 10)
                    {
                        esValido = false;
                        mensaje = "La nota debe estar entre 1 y 10.";
                    }
                }
                catch (FormatException)
                {
                    esValido = false;
                    mensaje = "La nota debe ser un numero valido.";
                }
            }

            errorProvider1.SetError(txtNota, mensaje);
            return esValido;
        }

        private bool ValidarFormulario()
        {
            bool nombreValido = ValidarNombre();
            bool apellidoValido = ValidarApellido();
            bool notaValida = ValidarNota();

            if (nombreValido == true && apellidoValido == true && notaValida == true)
            {
                return true;
            }

            return false;
        }

        private void txtNombre_Validating(object sender, CancelEventArgs e)
        {
            ValidarNombre();
        }

        private void txtNombre_Validated(object sender, EventArgs e)
        {
            errorProvider1.SetError(txtNombre, "");
        }

        private void txtApellido_Validating(object sender, CancelEventArgs e)
        {
            ValidarApellido();
        }

        private void txtApellido_Validated(object sender, EventArgs e)
        {
            errorProvider1.SetError(txtApellido, "");
        }

        private void txtNota_Validating(object sender, CancelEventArgs e)
        {
            ValidarNota();
        }

        private void txtNota_Validated(object sender, EventArgs e)
        {
            errorProvider1.SetError(txtNota, "");
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (ValidarFormulario() == false)
            {
                MessageBox.Show("Revise los datos ingresados.");
                return;
            }

            string nombre = txtNombre.Text;
            string apellido = txtApellido.Text;
            float nota = float.Parse(txtNota.Text);

            if (esModificacion == false)
            {
                alumnoFormulario = new Alumno(nombre, apellido, nota);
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
