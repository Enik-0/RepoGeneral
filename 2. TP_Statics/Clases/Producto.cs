using System.Text;

namespace Clases
{
    public class Producto
    {
        //Atributos
        //Todos los productos tienen la misma nacionalidad (Clase)
        //Cada producto tiene una marca (Instancia)
        //Cada producto tiene un precio (Instancia)
        //Cada producto tiene un Tipo de producto (Instancia)
        //Todos los productos aplican el mismo valor de descuento (Clase)
        //La cantidad de productos que se crearon (Clase)

        // ESTATICO puede ver lo estatico, pero no puede ver lo de instancia
        // Instancia puede ver lo estatico

        // Constructor estatico -> Se ejecuta una sola vez, no recibe parametros, solo puede inicializar Atri. Estaticos
        public string marca;
        double precio;
        string tipoDeProducto;

        public static string nacionalidad;
        static int cantidadProductos;
        static Random descuento;

        static Producto()
        {
            Producto.nacionalidad = "Argentina";
            Producto.cantidadProductos = 0;
            Producto.descuento = new Random();
        }

        public Producto(string marca, double precio, string tipo)
        {
            this.marca = marca;
            this.precio = precio;
            this.tipoDeProducto = tipo;
            Producto.cantidadProductos++;
        }

        public string Info() // Metodo de instancia
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("=====================================");
            sb.AppendLine($"Marca: {this.marca}");
            sb.AppendLine($"Precio: {this.precio}");
            sb.AppendLine($"Marca: {this.tipoDeProducto}");
            sb.AppendLine($"Marca: {Producto.nacionalidad}");
            sb.AppendLine("=====================================");

            return sb.ToString();
        }


        public static int GetCantidadProductos()
        {
            return Producto.cantidadProductos;
        }

        public static int AplicarDescuento(Producto p)
        {
            int descuentoAplicar = Producto.descuento.Next(5, 21);

            if(p.precio > 1000000)
            {
                p.precio = p.precio * descuentoAplicar / 100;
            }
            else
            {
                descuentoAplicar = 0;
            }

            return descuentoAplicar;
        }
    }
}
