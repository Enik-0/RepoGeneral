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
            if (centralita != llamada)
            {
                centralita.AgregarLlamada(llamada);
            }

            return centralita;
        }

        public static bool operator ==(Centralita centralita, Llamada llamada)
        {
            if (centralita is null || llamada is null)
            {
                return false;
            }

            foreach (Llamada actual in centralita.listaDeLlamadas)
            {
                if (actual == llamada)
                {
                    return true;
                }
            }

            return false;
        }

        public static bool operator !=(Centralita centralita, Llamada llamada)
        {
            return !(centralita == llamada);
        }

        private void AgregarLlamada(Llamada nuevaLlamada)
        {
            this.listaDeLlamadas.Add(nuevaLlamada);
        }

        private float CalcularGanancia(TipoLlamada tipo)
        {
            float ganancia = 0;

            foreach (Llamada llamada in this.listaDeLlamadas)
            {
                if (tipo == TipoLlamada.Todas || (tipo == TipoLlamada.Local && llamada is Local) || (tipo == TipoLlamada.Provincial && llamada is Provincial))
                {
                    ganancia += llamada.CostoLlamada;
                }
            }

            return ganancia;
        }

        public void OrdenarLlamadas()
        {
            this.listaDeLlamadas.Sort(Llamada.OrdenarPorDuracion);
        }

        private string Mostrar()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Razon social: {this.razonSocial}");
            sb.AppendLine($"Ganancia total: {this.GananciaPorTotal}");
            sb.AppendLine($"Ganancia por llamadas locales: {this.GananciaPorLocal}");
            sb.AppendLine($"Ganancia por llamadas provinciales: {this.GananciaPorProvincial}");

            foreach (Llamada llamada in this.listaDeLlamadas)
            {
                sb.AppendLine(llamada.ToString());
                sb.AppendLine();
            }

            return sb.ToString();
        }

        public override string ToString()
        {
            return this.Mostrar();
        }
    }
}
