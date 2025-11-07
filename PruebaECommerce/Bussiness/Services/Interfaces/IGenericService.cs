using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussiness.Services.Interfaces
{   
    // Interfaz genérica para los CRUD de Tienda y Cliente
    public interface IGenericService<TCreateDTO, TReadDTO, TUpdateDTO>
        where TCreateDTO : class
        where TReadDTO : class, new()
        where TUpdateDTO : class
    {
        Task<IEnumerable<TReadDTO>> GetAllAsync();
        Task AddAsync(TCreateDTO dto);
        Task UpdateAsync(int id, TUpdateDTO dto);  
        Task DeleteAsync(int id);
    }
}
