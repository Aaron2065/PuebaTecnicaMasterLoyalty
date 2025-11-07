using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace Bussiness.DTOs
{
    public class ArticuloCreateDTO
    {
        public string? Codigo { get; set; }
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public IFormFile? ImagenArchivo { get; set; }
        public string? Imagen { get; set; }
        public int Stock { get; set; }
        public ICollection<int>? TiendasIds { get; set; }
    }
}
