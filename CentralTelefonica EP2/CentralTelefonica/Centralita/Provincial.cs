using System;
using System.Text;

namespace Centralita
{
    public class Provincial : Llamada
    {
        public enum Franja
        {
            Franja_1,
            Franja_2,
            Franja_3
        }

        protected Franja franjaHoraria;

        public override float CostoLlamada
        {
            get { return this.CalcularCosto(); }
        }

        public Provincial(string origen, Franja miFranja, float duracion, string destino)
            : base(duracion, destino, origen)
        {
            this.franjaHoraria = miFranja;
        }

        public Provincial(Franja miFranja, Llamada llamada)
            : this(llamada.NroOrigen, miFranja, llamada.Duracion, llamada.NroDestino)
        {
        }

        private float CalcularCosto()
        {
            float valor;

            switch (this.franjaHoraria)
            {
                case Franja.Franja_1:
                    valor = 0.99f;
                    break;
                case Franja.Franja_2:
                    valor = 1.25f;
                    break;
                default:
                    valor = 0.66f;
                    break;
            }

            return this.Duracion * valor;
        }

        protected override string Mostrar()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(base.Mostrar());
            sb.AppendLine($"Franja: {this.franjaHoraria}");
            sb.Append($"Costo: {this.CostoLlamada}");
            return sb.ToString();
        }

        public override bool Equals(object? obj)
        {
            return obj is Provincial provincial &&
                   this.NroOrigen == provincial.NroOrigen &&
                   this.NroDestino == provincial.NroDestino;
        }

        public override int GetHashCode()
        {
            return (this.NroOrigen + this.NroDestino).GetHashCode();
        }

        public override string ToString()
        {
            return this.Mostrar();
        }
    }
}
