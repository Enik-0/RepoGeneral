using System;
using System.Collections.Generic;
using System.Text;

namespace Centralita
{
    public class Centralita
    {
        public enum TipoLlamada
        {
            Local,
            Provincial,
            Todas
        }

        private List<Llamada> listaDeLlamadas;
        private string razonSocial;

        public List<Llamada> Llamadas
        {
            get { return this.listaDeLlamadas; }
        }

        public float GananciaPorLocal
        {
            get { return this.CalcularGanancia(TipoLlamada.Local); }
        }

        public float GananciaPorProvincial
        {
            get { return this.CalcularGanancia(TipoLlamada.Provincial); }
        }

        public float GananciaPorTotal
        {
            get { return this.CalcularGanancia(TipoLlamada.Todas); }
        }

        public Centralita()
        {
            this.listaDeLlamadas = new List<Llamada>();
            this.razonSocial = "";
        }

        public Centralita(string razonSocial) : this()
        {
            this.razonSocial = razonSocial;
        }

        public static Centralita operator +(Centralita centralita, Llamada llamada)
        {
            centralita.AgregarLlamada(llamada);
            return centralita;
        }

        private void AgregarLlamada(Llamada llamada)
        {
            if (this.ExisteLlamada(llamada))
            {
                throw new CentralitaException("La llamada ya existe en la centralita.", "Centralita", "AgregarLlamada");
            }

            this.listaDeLlamadas.Add(llamada);
        }

        private bool ExisteLlamada(Llamada llamada)
        {
            foreach (Llamada actual in this.listaDeLlamadas)
            {
                if (actual.GetType() == llamada.GetType() &&
                    actual.NroOrigen == llamada.NroOrigen &&
                    actual.NroDestino == llamada.NroDestino)
                {
                    return true;
                }
            }

            return false;
        }

        private float CalcularGanancia(TipoLlamada tipo)
        {
            float ganancia = 0;

            foreach (Llamada llamada in this.listaDeLlamadas)
            {
                if (llamada is Local local &&
                    (tipo == TipoLlamada.Local || tipo == TipoLlamada.Todas))
                {
                    ganancia += local.CostoLlamada;
                }
                else if (llamada is Provincial provincial &&
                    (tipo == TipoLlamada.Provincial || tipo == TipoLlamada.Todas))
                {
                    ganancia += provincial.CostoLlamada;
                }
            }

            return ganancia;
        }

        public void OrdenarLlamadas()
        {
            this.listaDeLlamadas.Sort(Llamada.OrdenarPorDuracion);
        }

        public string Mostrar()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Razon social: {this.razonSocial}");
            sb.AppendLine($"Ganancia total: {this.GananciaPorTotal}");
            sb.AppendLine($"Ganancia por llamadas locales: {this.GananciaPorLocal}");
            sb.AppendLine($"Ganancia por llamadas provinciales: {this.GananciaPorProvincial}");
            sb.AppendLine("--- Detalle de llamadas ---");

            foreach (Llamada llamada in this.listaDeLlamadas)
            {
                if (llamada is Local local)
                {
                    sb.AppendLine(local.Mostrar());
                }
                else if (llamada is Provincial provincial)
                {
                    sb.AppendLine(provincial.Mostrar());
                }
                else
                {
                    sb.AppendLine(llamada.Mostrar());
                }
            }

            return sb.ToString();
        }
    }
}
