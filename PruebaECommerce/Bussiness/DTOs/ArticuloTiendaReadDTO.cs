using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussiness.DTOs
{
    public class ArticuloTiendaReadDTO
    {
        public int ArticuloId { get; set; }
        public string? ArticuloDescripcion { get; set; }
        public int TiendaId { get; set; }
        public string? TiendaSucursal { get; set; }
        public DateTime Fecha { get; set; }
    }
}
