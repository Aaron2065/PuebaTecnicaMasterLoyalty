using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{

    // Modelo de la relación entre Cliente y Articulo
    public class ClienteArticulo
    {
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }
        public int ArticuloId { get; set; }
        public Articulo? Articulo { get; set; }
        public DateTime Fecha { get; set; }
    }
}
