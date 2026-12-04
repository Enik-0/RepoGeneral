namespace Clases
{
    public class Alumno
    {
        private int legajo;
        private string nombre;
        private string apellido;
        private float nota;

        public Alumno()
            : this("", "", 0)
        {
        }

        public Alumno(string nombre, string apellido, float nota)
        {
            this.nombre = nombre;
            this.apellido = apellido;
            this.nota = nota;
        }

        public Alumno(int legajo, string nombre, string apellido, float nota)
            : this(nombre, apellido, nota)
        {
            this.legajo = legajo;
        }

        public int Legajo
        {
            get
            {
                return legajo;
            }
            set
            {
                legajo = value;
            }
        }

        public string Nombre
        {
            get
            {
                return nombre;
            }
            set
            {
                nombre = value;
            }
        }

        public string Apellido
        {
            get
            {
                return apellido;
            }
            set
            {
                apellido = value;
            }
        }

        public float Nota
        {
            get
            {
                return nota;
            }
            set
            {
                nota = value;
            }
        }

        public override string ToString()
        {
            return $"{legajo} - {apellido} - {nombre} - {nota}";
        }
    }
}
