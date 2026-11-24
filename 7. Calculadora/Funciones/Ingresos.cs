namespace Funciones
{
    public class Ingresos
    {
        public static int PedirEntero(string mensaje, int minimo, int maximo)
        {
            int numero;

            Console.Write($"{mensaje}");
            numero = int.Parse(Console.ReadLine());
            while (numero < minimo || numero > maximo)
            {
                Console.Write($"Error, {mensaje}: ");
                numero = int.Parse(Console.ReadLine());
            }

            return numero;
        }

        public static float PedirFlotante(string mensaje, float minimo, float maximo)
        {
            float numero;

            Console.Write($"{mensaje}: ");
            numero = float.Parse(Console.ReadLine());
            while (numero < minimo || numero > maximo)
            {
                Console.Write($"Error, {mensaje}: ");
                numero = int.Parse(Console.ReadLine());
            }

            return numero;
        }

        public static string PedirCadena(string mensaje, int minimo, int maximo)
        {
            string cadena;
            int largo;

            Console.Write($"{mensaje}: ");
            cadena = (Console.ReadLine());
            largo = cadena.Length;

            while (largo < minimo || largo > maximo)
            {
                Console.Write($"Error, {mensaje}");
                cadena = (Console.ReadLine());
                largo = cadena.Length;
            }

            return cadena;
        }
    }
}
