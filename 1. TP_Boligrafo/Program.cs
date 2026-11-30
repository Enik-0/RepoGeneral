using System;

namespace Objetos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Boligrafo boliAzul = new Boligrafo("Azul", "Fino");
            Boligrafo boliRojo = new Boligrafo("Roja", "Grueso");

            Console.WriteLine("/// Boligrafo Azul ///");
            boliAzul.MostrarBoligrafo();
            Console.WriteLine(boliAzul.Escribir("ger tiene un bigote barbaro"));
            boliAzul.MostrarBoligrafo();
            Console.WriteLine(boliAzul.Recargar(22));
            boliAzul.MostrarBoligrafo();
            Console.WriteLine("////////////////////////////////////////////");
            Console.WriteLine("/// Boligrafo Rojo ///");
            boliRojo.MostrarBoligrafo();
            Console.WriteLine(boliRojo.Escribir("tomo mucho mate amargo"));
            boliRojo.MostrarBoligrafo();
            Console.WriteLine(boliRojo.Recargar(67));
            boliRojo.MostrarBoligrafo();
        }
    }
}
