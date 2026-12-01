using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Administrador_de_Discos
{
    internal class Disco
    {
        public string Titulo { get; set; }
        public int CantidadCanciones { get; set; }
        public string Genero { get; set; }
        public string Formato { get; set; }
        public DateTime FechaLanzamiento { get; set; }
        public string UrlImagen { get; set; }
    }
}
