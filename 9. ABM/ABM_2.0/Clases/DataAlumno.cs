using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace Clases
{
    public class DataAlumno
    {
        string connectionString;

        public DataAlumno(string server, string database)
        {
            connectionString = $"Server={server}; Database={database}; User ID=root; Password=;";
        }

        private MySqlConnection ObtenerConexion()
        {
            return new MySqlConnection(connectionString);
        }

        public List<Alumno> SeleccionarAlumnos()
        {
            List<Alumno> listaAlumnos = new List<Alumno>();

            try
            {
                MySqlConnection conexion = ObtenerConexion();
                conexion.Open();

                string query = "SELECT legajo, nombre, apellido, nota FROM alumnos ORDER BY legajo";
                MySqlCommand comando = new MySqlCommand(query, conexion);
                MySqlDataReader reader = comando.ExecuteReader();

                while (reader.Read())
                {
                    int legajo = reader.GetInt32("legajo");
                    string nombre = reader.GetString("nombre");
                    string apellido = reader.GetString("apellido");
                    float nota = reader.GetFloat("nota");

                    Alumno miAlumno = new Alumno(legajo, nombre, apellido, nota);

                    listaAlumnos.Add(miAlumno);
                }

                reader.Close();
                conexion.Close();
            }
            catch (MySqlException ex)
            {
                throw new Exception("No se pudieron recuperar los alumnos de la base de datos.", ex);
            }

            return listaAlumnos;
        }

        public int InsertarAlumno(Alumno UnAlumno)
        {
            int legajo = 0;

            try
            {
                MySqlConnection conexion = ObtenerConexion();
                conexion.Open();

                string query = "INSERT INTO alumnos (nombre, apellido, nota) VALUES (@nombre, @apellido, @nota)";
                MySqlCommand comando = new MySqlCommand(query, conexion);
                comando.Parameters.AddWithValue("@nombre", UnAlumno.Nombre);
                comando.Parameters.AddWithValue("@apellido", UnAlumno.Apellido);
                comando.Parameters.AddWithValue("@nota", UnAlumno.Nota);

                comando.ExecuteNonQuery();

                legajo = Convert.ToInt32(comando.LastInsertedId);
                UnAlumno.Legajo = legajo;

                conexion.Close();
            }
            catch (MySqlException ex)
            {
                throw new Exception("No se pudo insertar el alumno en la base de datos.", ex);
            }

            return legajo;
        }

        public int ModificarAlumno(Alumno UnAlumno)
        {
            int cantidad = 0;

            try
            {
                MySqlConnection conexion = ObtenerConexion();
                conexion.Open();

                string query = "UPDATE alumnos SET nombre = @nombre, apellido = @apellido, nota = @nota WHERE legajo = @legajo";
                MySqlCommand comando = new MySqlCommand(query, conexion);
                comando.Parameters.AddWithValue("@nombre", UnAlumno.Nombre);
                comando.Parameters.AddWithValue("@apellido", UnAlumno.Apellido);
                comando.Parameters.AddWithValue("@nota", UnAlumno.Nota);
                comando.Parameters.AddWithValue("@legajo", UnAlumno.Legajo);

                cantidad = comando.ExecuteNonQuery();

                conexion.Close();
            }
            catch (MySqlException ex)
            {
                throw new Exception("No se pudo modificar el alumno en la base de datos.", ex);
            }

            return cantidad;
        }

        public int EliminarAlumno(int legajo)
        {
            int cantidad = 0;

            try
            {
                MySqlConnection conexion = ObtenerConexion();
                conexion.Open();

                string query = "DELETE FROM alumnos WHERE legajo = @legajo";
                MySqlCommand comando = new MySqlCommand(query, conexion);
                comando.Parameters.AddWithValue("@legajo", legajo);

                cantidad = comando.ExecuteNonQuery();

                conexion.Close();
            }
            catch (MySqlException ex)
            {
                throw new Exception("No se pudo eliminar el alumno de la base de datos.", ex);
            }

            return cantidad;
        }
    }
}
