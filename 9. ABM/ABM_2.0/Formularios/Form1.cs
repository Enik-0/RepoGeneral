using Clases;
using System.Xml.Serialization;
namespace Formularios
{
    public partial class Form1 : Form
    {
        List<Alumno> listaFormulario;
        public Form1()
        {
            InitializeComponent();
            //listaFormulario = new List<Alumno>();
            //listaFormulario.Add(new Alumno(1, "Juan", "Perez", 8));
            //listaFormulario.Add(new Alumno(2, "María", "Gómez", 9));
            //listaFormulario.Add(new Alumno(3, "Pedro", "Rodríguez", 7));
            //listaFormulario.Add(new Alumno(4, "Ana", "Martínez", 10));


        }

        private void listarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmLista frmListado = new FrmLista(listaFormulario);
            frmListado.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void cargarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAlumno nuevoAlumno = new FrmAlumno();
            if (nuevoAlumno.ShowDialog() == DialogResult.OK)
            {
                listaFormulario.Add(nuevoAlumno.AlumnoFormulario);
                MessageBox.Show("Alumno agregado");
            }
            else
            {
                MessageBox.Show("Accion cancelada");

            }
        }

        private void guardarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string path = $@"{Environment.GetFolderPath(Environment.SpecialFolder.Desktop)}\registroAlumnos.xml";
            Serializadora.EscribirXML(listaFormulario, path);
        }

        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string path = $@"{Environment.GetFolderPath(Environment.SpecialFolder.Desktop)}\registroAlumnos.xml";
            listaFormulario = Serializadora.LeerXML(path);
        }
    }
}
