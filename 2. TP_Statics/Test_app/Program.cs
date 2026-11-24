using Clases;

namespace Test_app
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Instancia
            Producto p1 = new Producto("Ayudin", 500, "Limpieza");

            Console.WriteLine(Producto.nacionalidad);

            Console.WriteLine(Producto.GetCantidadProductos());

            Console.WriteLine(p1.Info());



        }
    }
}
