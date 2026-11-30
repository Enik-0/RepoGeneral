namespace BibliotecaAlumnos
{
    public class Alumno
    {
        public string Nombre { get; set; }

        public Alumno(string nombre)
        {
            Nombre = nombre;
        }
    }
    public class ListaAlumnos
    {
        private List<Alumno> alumnos = new List<Alumno>();

        public void AgregarAlumno(string nombre)
        {
            Alumno alumno = new Alumno(nombre);

            alumnos.Add(alumno);
        }

        public void MostrarAlumnos()
        {
            foreach (Alumno alumno in alumnos)
            {
                Console.WriteLine(alumno.Nombre);
            }
        }

        public bool BuscarAlumno(string nombre)
        {
            foreach (Alumno alumno in alumnos)
            {
                if (alumno.Nombre == nombre)
                {
                    return true;
                }
            }

            return false;
        }

        public bool EliminarAlumno(string nombre)
        {
            foreach (Alumno alumno in alumnos)
            {
                if (alumno.Nombre == nombre)
                {
                    alumnos.Remove(alumno);
                    return true;
                }
            }

            return false;
        }

        public void OrdenarAlumnos()
        {
            alumnos.Sort((a, b) => a.Nombre.CompareTo(b.Nombre));
        }

        public int CantidadAlumnos()
        {
            return alumnos.Count;
        }
        
        public void EliminarTodos()
        {
            alumnos.Clear();
        }
    }
}