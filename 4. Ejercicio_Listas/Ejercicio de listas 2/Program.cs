namespace Ejercicio_de_listas_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Eliminar productos sin stock

            List<int> stock = new List<int>();

            stock.Add(10);
            stock.Add(0);
            stock.Add(4);
            stock.Add(0);
            stock.Add(8);
            stock.Add(3);
            stock.Add(0);
            stock.Add(15);

            for (int i = stock.Count - 1; i >= 0; i--)
            {
                if (stock[i] == 0)
                {
                    stock.RemoveAt(i);
                }
            }

            foreach (int cantidad in stock)
            {
                Console.WriteLine(cantidad);
            }

            // 14 Registro de temperaturas

            List<int> temperaturas = new List<int>();
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"Ingrese una temperatura: ");
                int temperatura = int.Parse(Console.ReadLine());

                temperaturas.Add(temperatura);
            }

            Console.WriteLine("Temperaturas ingresadas:");
            foreach (int temperatura in temperaturas)
            {
                Console.WriteLine(temperatura);
            }

            Console.WriteLine($"Cantidad de temperaturas: {temperaturas.Count}");

            temperaturas.Sort();

            Console.WriteLine("Temperaturas ordenadas:");
            foreach (int temperatura in temperaturas)
            {
                Console.WriteLine(temperatura);
            }

            Console.WriteLine($"Temperatura mas baja: {temperaturas[0]}");
            Console.WriteLine($"Temperatura mas alta: {temperaturas[temperaturas.Count - 1]}");

            // 15. Sistema de alumnos


        }
    }
}
