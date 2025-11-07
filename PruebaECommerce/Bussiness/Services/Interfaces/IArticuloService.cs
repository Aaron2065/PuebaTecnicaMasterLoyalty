using Bussiness.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussiness.Services.Interfaces
{
    // Interfaz de Articulo que a su vez implementa la interfaz generica
    public interface IArticuloService : IGenericService<ArticuloCreateDTO, ArticuloReadDTO, ArticuloCreateDTO>
    {
        Task<IEnumerable<ArticuloReadDTO>> GetByTiendaAsync(int tiendaId);
    }
}
