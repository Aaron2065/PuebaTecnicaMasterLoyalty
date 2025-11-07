using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussiness.DTOs
{
    public class TiendaCreateDTO
    {
        public string? Sucursal { get; set; }
        public string? Direccion { get; set; }
        public ICollection<int>? ArticulosIds { get; set; }
    }
}
