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

        public float CostoLlamada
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

        public new string Mostrar()
        {
            string datosLlamada = base.Mostrar();
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(datosLlamada);
            sb.AppendLine($"Franja: {this.franjaHoraria}");
            sb.AppendLine($"Costo: {this.CostoLlamada}");
            return sb.ToString();
        }
    }
}
