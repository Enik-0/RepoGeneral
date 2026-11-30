namespace Ejercicio_de_listas
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // 1. Lista de invitados

            List<string> invitados = new List<string>();

            invitados.Add("Juan");
            invitados.Add("Ana");
            invitados.Add("Pedro");
            invitados.Add("Lucia");

            foreach (string nombre in invitados)
            {
                Console.WriteLine(nombre);
            }

            // 2. Cantidad de materias

            List<string> materias = new List<string>();

            materias.Add("Programacion");
            materias.Add("Matematica");
            materias.Add("Ingles");
            materias.Add("Base de Datos");
            materias.Add("Sistemas");

            Console.WriteLine($"Cantidad de materias: {materias.Count}");

            // 3.Buscar un producto

            List<string> productos = new List<string>();

            productos.Add("Mouse");
            productos.Add("Teclado");
            productos.Add("Monitor");
            productos.Add("Auriculares");

            Console.WriteLine("Ingrese un producto: ");
            string producto = Console.ReadLine();

            if (productos.Contains(producto) == true)
            {
                Console.WriteLine("El producto existe");
            }
            else
            {
                Console.WriteLine("El producto no existe");
            }

            // 4.Eliminar una materia

            materias.Remove("Ingles");
            foreach (string materia in materias)
            {
                Console.WriteLine(materia);
            }

            // 5. Eliminar por posicion

            List<string> ciudades = new List<string>();

            ciudades.Add("Buenos Aires");
            ciudades.Add("Cordoba");
            ciudades.Add("Rosario");
            ciudades.Add("Mendoza");
            ciudades.Add("Salta");

            Console.WriteLine("Lista antes de eliminar: ");
            foreach (string ciudad in ciudades)
            {
                Console.WriteLine(ciudad);
            }

            ciudades.RemoveAt(2);

            Console.WriteLine("Lista despues de eliminar: ");
            foreach (string ciudad in ciudades)
            {
                Console.WriteLine(ciudad);
            }

            // 6. Agregar un elemento en el lugar correcto

            List<string> dias = new List<string>();

            dias.Add("Lunes");
            dias.Add("Martes");
            dias.Add("Jueves");
            dias.Add("Viernes");

            dias.Insert(2, "Miercoles");

            foreach (string dia in dias)
            {
                Console.WriteLine(dia);
            }

            // 7. Encontrar la posicion de un elemento

            List<string> marcas = new List<string>();

            marcas.Add("Ford");
            marcas.Add("Toyota");
            marcas.Add("Fiat");
            marcas.Add("Chevrolet");
            marcas.Add("Volkswagen");

            int posicion = marcas.IndexOf("Fiat");
            Console.WriteLine($"La posicion de Fiat es: {posicion}");

            // 8. Ordenar Precios

            List<int> precios = new List<int>();

            precios.Add(2500);
            precios.Add(800);
            precios.Add(1200);
            precios.Add(5000);
            precios.Add(1750);

            precios.Sort();
            foreach (int precio in precios)
            {
                Console.WriteLine(precio);
            }

            // 9. Invertir el orden de llegada

            List<string> participantes = new List<string>();

            participantes.Add("Ana");
            participantes.Add("Pedro");
            participantes.Add("Juan");
            participantes.Add("Lucia");
            participantes.Add("Carlos");

            participantes.Reverse();
            foreach (string participante in participantes)
            {
                Console.WriteLine(participante);
            }

            // 10. Limpiar una lista de compras

            List<string> compras = new List<string>();

            compras.Add("Pan");
            compras.Add("Leche");
            compras.Add("Arroz");
            compras.Add("Fideos");
            compras.Add("Huevos");

            Console.WriteLine($"Cantidad antes: {compras.Count}");

            compras.Clear();

            Console.WriteLine($"Cantidad despues: {compras.Count}");

            // 11. Buscar la primera nota aprobada

            List<int> notas = new List<int>();

            notas.Add(3);
            notas.Add(4);
            notas.Add(7);
            notas.Add(5);
            notas.Add(8);
            notas.Add(9);

            bool encontrado = false;

            foreach (int nota in notas)
            {
                if (nota >= 6)
                {
                    Console.WriteLine($"La primera nota aprobada es: {nota}");
                    encontrado = true;
                }
            }

            // 12. Obtener solamente los aprobados

            foreach (int nota in notas)
            {
                if (nota >= 6)
                {
                    Console.WriteLine($"Nota aprobada: {nota}");
                }

            }
        }
    }
}
