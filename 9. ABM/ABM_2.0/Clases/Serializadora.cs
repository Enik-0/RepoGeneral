using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Clases
{
    public class Serializadora
    {
        public static void EscribirXML(List<Alumno> lista, string path)
        {
            using(StreamWriter sw = new StreamWriter(path, false))
            {
                XmlSerializer serializadora = new XmlSerializer(typeof(List<Alumno>));
                serializadora.Serialize(sw, lista);
            }
        }

        public static List<Alumno> LeerXML(string path)
        {
            List<Alumno> lista;
            using (StreamReader sr = new StreamReader(path))
            {
                XmlSerializer serializador = new XmlSerializer(typeof(List<Alumno>));
                lista = (List<Alumno>)serializador.Deserialize(sr);
            }
            return lista;
        }
    }
}
