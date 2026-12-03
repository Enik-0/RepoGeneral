using System;
using System.Collections.Generic;
using System.Text;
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

        public int InsertarAlumno(Alumno UnAlumno)
        {

            int cantidad = 0;
            try
            {
                MySqlConnection conexion = ObtenerConexion();
                conexion.Open();


                string query = "INSERT INTO Alumnos (nombre, apellido, nota) VALUES (@nombre, @apellido, @nota)";
                MySqlCommand comando = new MySqlCommand(query, conexion);
                comando.Parameters.AddWithValue("@nombre", UnAlumno.Nombre);
                comando.Parameters.AddWithValue("@apellido", UnAlumno.Apellido);
                comando.Parameters.AddWithValue("@nota", UnAlumno.Nota);

                cantidad = comando.ExecuteNonQuery();
            }

            catch (MySqlException ex)
            {
                throw ex;
            }

            return cantidad;
        }

        public int ModificarAlumno(Alumno UnAlumno)
        {

            int cantidad = 0;
            try
            {
                MySqlConnection conexion = ObtenerConexion();
                conexion.Open();


                string query = "UPDATE Alumnos SET nombre = @nombre, apellido = @apellido, nota = @nota WHERE legajo = @legajo";
                MySqlCommand comando = new MySqlCommand(query, conexion);
                comando.Parameters.AddWithValue("@nombre", UnAlumno.Nombre);
                comando.Parameters.AddWithValue("@apellido", UnAlumno.Apellido);
                comando.Parameters.AddWithValue("@nota", UnAlumno.Nota);
                comando.Parameters.AddWithValue("@legajo", UnAlumno.Legajo);

                cantidad = comando.ExecuteNonQuery();
            }

            catch (MySqlException ex)
            {
                throw ex;
            }

            return cantidad;
        }

        public int eliminarAlumno(int legajo)
        {

            int cantidad = 0;
            try
            {
                MySqlConnection conexion = ObtenerConexion();
                conexion.Open();


                string query = "DELETE FROM Alumnos WHERE legajo = @legajo";
                MySqlCommand comando = new MySqlCommand(query, conexion);
                comando.Parameters.AddWithValue("@legajo", legajo);

                cantidad = comando.ExecuteNonQuery();
            }

            catch (MySqlException ex)
            {
                throw ex;
            }

            return cantidad;
        }


        private MySqlConnection ObtenerConexion()
        {
            return new MySqlConnection(connectionString);
        }

        public List<Alumno> ObtenerAlumnos()
        {
            List<Alumno> listaAlumnos = new List<Alumno>();

            try
            {
            MySqlConnection conexion = ObtenerConexion();
                conexion.Open();


                string query = "SELECT * FROM alumnos";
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

            }
            catch(MySqlException ex)
            {
                throw ex;
            }


            return listaAlumnos;
        }


    }
}
