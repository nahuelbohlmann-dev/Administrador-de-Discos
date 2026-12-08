using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Disco
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public Estilo Genero { get; set; }
        public TipoEdicion Formato { get; set; }
        //para mostrar de esa forma en el DataGridView
        [DisplayName("Fecha Lanzamiento")]
        public DateTime FechaLanzamiento { get; set; }
        public string UrlImagen { get; set; }
    }
}
