using Bussiness.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussiness.Services.Interfaces
{
    // Interfaz de Tienda que a su vez implementa la interfaz generica
    public interface ITiendaService : IGenericService<TiendaCreateDTO, TiendaReadDTO, TiendaCreateDTO>
    {
    }
}
