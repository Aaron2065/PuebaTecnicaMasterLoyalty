using Bussiness.DTOs;
using Bussiness.Services.Interfaces;
using Data;
using Data.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bussiness.Services.Implementations
{
    public class TiendaService : ITiendaService
    {
        private readonly ApplicationDbContext _context;

        // Inyeccion del DbContext
        public TiendaService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Logica de negocio para obtener todas las tiendas
        public async Task<IEnumerable<TiendaReadDTO>> GetAllAsync()
        {
            return await _context.Tiendas
                .Include(t => t.ArticuloTienda!)
                    .ThenInclude(at => at.Articulo)
                .Select(t => new TiendaReadDTO
                {
                    Id = t.Id,
                    Sucursal = t.Sucursal,
                    Direccion = t.Direccion,

                    Articulos = t.ArticuloTienda!
                        .Select(at => new ArticuloTiendaReadDTO
                        {
                            ArticuloId = at.ArticuloId,
                            ArticuloDescripcion = at.Articulo!.Descripcion,
                            TiendaId = t.Id,
                            TiendaSucursal = t.Sucursal,
                            Fecha = at.Fecha
                        })
                        .ToList()
                })
                .ToListAsync();
        }

        // Logica de negocio para crear una tienda
        public async Task AddAsync(TiendaCreateDTO dto)
        {
            var tienda = new Tienda
            {
                Sucursal = dto.Sucursal,
                Direccion = dto.Direccion
            };

            await _context.Tiendas.AddAsync(tienda);
            await _context.SaveChangesAsync();
        }

        // Logica de negocio para actualizar una tienda
        public async Task UpdateAsync(int id, TiendaCreateDTO dto)
        {
            var tienda = await _context.Tiendas.FindAsync(id);

            if(tienda == null)
            {
                throw new KeyNotFoundException("Tienda no encontrada");
            }

            tienda.Sucursal = dto.Sucursal;
            tienda.Direccion = dto.Direccion;

            await _context.SaveChangesAsync();
        }

        // Logica de negocio para eliminar una tienda
        public async Task DeleteAsync(int id)
        {
            var tienda = await _context.Tiendas.FindAsync(id);

            if (tienda != null)
            {
                _context.Tiendas.Remove(tienda);
                await _context.SaveChangesAsync();
            }
        }
    }
}
