using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussiness.DTOs
{
    public class ClienteArticuloReadDTO
    {
        public int ArticuloId { get; set; }
        public string? ArticuloDescripcion { get; set; }
        public string? Codigo { get; set; }
        public decimal Precio { get; set; }
        public string? Imagen { get; set; }
        public DateTime Fecha { get; set; }
    }
}
