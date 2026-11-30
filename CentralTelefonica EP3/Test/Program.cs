using System;
using Centralita;

namespace Test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Centralita.Centralita centralita = new Centralita.Centralita("Telecentro SA");

            Local l1 = new Local("1111-1111", 30, "2222-2222", 0.65f);
            Llamada base2 = new Llamada(10, "4444-4444", "3333-3333");
            Local l2 = new Local(base2, 0.65f);

            Provincial p1 = new Provincial("5555-5555", Provincial.Franja.Franja_1, 21, "6666-6666");
            Llamada base4 = new Llamada(50, "8888-8888", "7777-7777");
            Provincial p2 = new Provincial(Provincial.Franja.Franja_3, base4);

            Console.WriteLine("===== ALTAS VALIDAS =====");

            try
            {
                RegistrarLlamada(centralita, l1);
                RegistrarLlamada(centralita, l2);
                RegistrarLlamada(centralita, p1);
                RegistrarLlamada(centralita, p2);
                Console.WriteLine("Se registraron las cuatro llamadas validas.");
            }
            finally
            {
                Console.WriteLine("Fin de la operacion de alta.");
            }

            Console.WriteLine("===== ANTES DE ORDENAR =====");
            Console.WriteLine(centralita.Mostrar());

            centralita.OrdenarLlamadas();

            Console.WriteLine("===== DESPUES DE ORDENAR =====");
            Console.WriteLine(centralita.Mostrar());

            Console.WriteLine("===== LLAMADA DUPLICADA =====");

            Local duplicada = new Local("1111-1111", 15, "2222-2222", 0.80f);

            try
            {
                RegistrarLlamada(centralita, duplicada);
                Console.WriteLine("La llamada se registro.");
            }
            catch (CentralitaException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Clase: {ex.NombreClase}");
                Console.WriteLine($"Metodo: {ex.NombreMetodo}");
            }
            finally
            {
                Console.WriteLine("Fin de la operacion de duplicado.");
            }

            Console.WriteLine("===== DURACION INVALIDA =====");

            try
            {
                new Local("9999-9999", 0, "0000-0000", 0.65f);
                Console.WriteLine("La llamada se creo.");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine("===== COSTO INVALIDO =====");

            try
            {
                new Local("9999-9999", 10, "0000-0000", 0);
                Console.WriteLine("La llamada se creo.");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine("===== CONVERSION INVALIDA =====");

            try
            {
                Local convertida = CrearLocalDesdeTexto("1212-1212", "treinta", "1313-1313", 0.65f);
                RegistrarLlamada(centralita, convertida);
                Console.WriteLine("La llamada se creo.");
            }
            catch (CentralitaException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");

                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Excepcion original: {ex.InnerException.GetType().Name}");
                }
            }
            finally
            {
                Console.WriteLine("Fin de la operacion de conversion.");
            }

            Console.WriteLine($"Llamadas registradas: {centralita.Llamadas.Count}");
            Console.WriteLine("El programa continua funcionando.");
        }

        static void RegistrarLlamada(Centralita.Centralita centralita, Llamada llamada)
        {
            centralita += llamada;
        }

        static Local CrearLocalDesdeTexto(string origen, string duracionTexto, string destino, float costo)
        {
            try
            {
                float duracion = float.Parse(duracionTexto);
                return new Local(origen, duracion, destino, costo);
            }
            catch (FormatException ex)
            {
                throw new CentralitaException("La duracion ingresada no es un numero valido.", "Program", "CrearLocalDesdeTexto", ex);
            }
        }
    }
}
