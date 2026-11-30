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
            Local baseL2 = new Local("3333-3333", 10, "4444-4444", 0.65f);
            Local l2 = new Local(baseL2, 0.70f);

            Provincial p1 = new Provincial("5555-5555", Provincial.Franja.Franja_1, 21, "6666-6666");
            Provincial baseP2 = new Provincial("7777-7777", Provincial.Franja.Franja_2, 50, "8888-8888");
            Provincial p2 = new Provincial(Provincial.Franja.Franja_3, baseP2);

            centralita += l1;
            centralita += l2;
            centralita += p1;
            centralita += p2;

            centralita += new Local("1111-1111", 5, "2222-2222", 0.90f);

            centralita.OrdenarLlamadas();

            Console.Write(centralita.ToString());
        }
    }
}
