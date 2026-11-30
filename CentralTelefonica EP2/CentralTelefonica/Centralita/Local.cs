using System;
using System.Text;

namespace Centralita
{
    public class Local : Llamada
    {
        protected float costo;

        public override float CostoLlamada
        {
            get { return this.CalcularCosto(); }
        }

        public Local(string origen, float duracion, string destino, float costo)
            : base(duracion, destino, origen)
        {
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

        protected override string Mostrar()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(base.Mostrar());
            sb.Append($"Costo: {this.CostoLlamada}");
            return sb.ToString();
        }

        public override bool Equals(object? obj)
        {
            return obj is Local local &&
                   this.NroOrigen == local.NroOrigen &&
                   this.NroDestino == local.NroDestino;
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
