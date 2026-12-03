using System;
using System.Text;

namespace Centralita
{
    public class Local : Llamada
    {
        protected float costo;

        public float CostoLlamada
        {
            get { return this.CalcularCosto(); }
        }

        public Local(string origen, float duracion, string destino, float costo)
            : base(duracion, destino, origen)
        {
            if (costo <= 0)
            {
                throw new ArgumentOutOfRangeException("costo", "El costo por unidad debe ser mayor a cero.");
            }

            this.costo = costo;
        }

        public Local(Llamada llamada, float costo)
            : this(llamada.NroOrigen, llamada.Duracion, llamada.NroDestino, costo)
        {
        }

        private float CalcularCosto()
        {
            return this.Duracion * this.costo;
        }

        public new string Mostrar()
        {
            string datosLlamada = base.Mostrar();
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(datosLlamada);
            sb.AppendLine($"Costo: {this.CostoLlamada}");
            return sb.ToString();
        }
    }
}
