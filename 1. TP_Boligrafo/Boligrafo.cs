using System;

namespace Objetos
{
    internal class Boligrafo
    {
        //Atributos
        private int capacidadTintaMaxima;
        private string grosorPunta;
        private string color;
        private int cantidadTinta;

        //Constructor
        public Boligrafo(string color, string grosorPunta)
        {
            this.color = color;
            this.grosorPunta = grosorPunta;
            this.capacidadTintaMaxima = 100;
            this.cantidadTinta = 80;
        }

        //Metodos
        public string Escribir(string texto)
        {
            int gasto = texto.Length;
            if (grosorPunta == "Grueso")
            {
                gasto *= 2;
            }
            if (gasto <= cantidadTinta)
            {
                cantidadTinta -= gasto;
                return texto;
            }
            else
            {
                return "No alcanza la tinta";
            }
        }

        public string Recargar(int cantidad)
        {
            cantidadTinta += cantidad;

            if (cantidadTinta > capacidadTintaMaxima)
            {
                int sobrante = cantidadTinta - capacidadTintaMaxima;
                cantidadTinta = capacidadTintaMaxima;
                return $"Lapicera recargada y sobro {sobrante} de tinta";
            }
            else
            {
                return "Lapicera recargada";
            }
        }

        public void MostrarBoligrafo()
        {
            Console.WriteLine($"Color: {color} - Grosor: {grosorPunta} - Tinta: {cantidadTinta}/{capacidadTintaMaxima}");
        }
    }
}
