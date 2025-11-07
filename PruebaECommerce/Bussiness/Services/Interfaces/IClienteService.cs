using Bussiness.DTOs;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussiness.Services.Interfaces
{
    // Interfaz de Cliente que a su vez implementa la interfaz generica
    public interface IClienteService : IGenericService<ClienteCreateDTO, ClienteReadDTO, ClienteCreateDTO>
    {
        Task<IEnumerable<ClienteArticuloReadDTO>> GetArticulosByClienteAsync(int clienteId);
        Task<Cliente> AsociarArticuloAsync(int clienteId, int articuloId);
        Task EliminarArticulosClienteAsync(int clienteId);
        Task EliminarArticuloClienteAsync(int clienteId, int articuloId);


    }
}
