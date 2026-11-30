using System;
using Centralita;

namespace Test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Centralita.Centralita centralita = new Centralita.Centralita("Telecentro SA");

            // Llamadas Local
            Local l1 = new Local("1111-1111", 30, "2222-2222", 0.65f);
            Llamada base2 = new Llamada(10, "4444-4444", "3333-3333");
            Local l2 = new Local(base2, 0.65f);

            // Llamadas Provincial
            Provincial p1 = new Provincial("5555-5555", Provincial.Franja.Franja_1, 21, "6666-6666");
            Llamada base4 = new Llamada(50, "8888-8888", "7777-7777");
            Provincial p2 = new Provincial(Provincial.Franja.Franja_3, base4);

            centralita.Llamadas.Add(l1);
            centralita.Llamadas.Add(l2);
            centralita.Llamadas.Add(p1);
            centralita.Llamadas.Add(p2);

            Console.WriteLine("===== ANTES DE ORDENAR =====");
            Console.WriteLine(centralita.Mostrar());

            centralita.OrdenarLlamadas();

            Console.WriteLine("===== DESPUES DE ORDENAR =====");
            Console.WriteLine(centralita.Mostrar());
        }
    }
}
