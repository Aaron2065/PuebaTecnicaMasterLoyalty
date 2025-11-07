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
    public class ArticuloService : IArticuloService
    {
        private readonly ApplicationDbContext _context;

        // Inyeccion del DbContext
        public ArticuloService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Logica de negocio para obtener todos los articulos
        public async Task<IEnumerable<ArticuloReadDTO>> GetAllAsync()
        {
            return await _context.Articulos
                .Include(a => a.ArticuloTienda!)
                    .ThenInclude(at => at.Tienda)
                .Select(a => new ArticuloReadDTO
                {
                    Id = a.Id,
                    Codigo = a.Codigo,
                    Descripcion = a.Descripcion,
                    Precio = a.Precio,
                    Imagen = a.Imagen,
                    Stock = a.Stock,

                    Tiendas = a.ArticuloTienda!
                        .Select(at => new ArticuloTiendaReadDTO
                        {
                            ArticuloId = a.Id,
                            ArticuloDescripcion = a.Descripcion,
                            TiendaId = at.TiendaId,
                            TiendaSucursal = at.Tienda!.Sucursal,
                            Fecha = at.Fecha
                        })
                        .ToList()
                })
                .ToListAsync();
        }

        // Logica de negocio para obtener los articulos asociados a una tienda
        public async Task<IEnumerable<ArticuloReadDTO>> GetByTiendaAsync(int tiendaId)
        {
            var articulos = await _context.ArticuloTiendas
                .Where(at => at.TiendaId == tiendaId)
                .Include(at => at.Articulo)
                .Select(at => new ArticuloReadDTO
                {
                    Id = at.Articulo!.Id,
                    Codigo = at.Articulo.Codigo,
                    Descripcion = at.Articulo.Descripcion,
                    Precio = at.Articulo.Precio,
                    Imagen = at.Articulo.Imagen,
                    Stock = at.Articulo.Stock,
                    Tiendas = new List<ArticuloTiendaReadDTO>
                    {
                new ArticuloTiendaReadDTO
                {
                    ArticuloId = at.ArticuloId,
                    ArticuloDescripcion = at.Articulo.Descripcion,
                    TiendaId = at.TiendaId,
                    TiendaSucursal = at.Tienda!.Sucursal,
                    Fecha = at.Fecha
                }
                    }
                })
                .ToListAsync();

            return articulos;
        }

        // Logica de negocio para crear un articulo
        public async Task AddAsync(ArticuloCreateDTO dto)
        {
            var articulo = new Articulo
            {
                Codigo = dto.Codigo,
                Descripcion = dto.Descripcion,
                Precio = dto.Precio,
                Imagen = dto.Imagen ?? string.Empty,
                Stock = dto.Stock
            };

            await _context.Articulos.AddAsync(articulo);
            await _context.SaveChangesAsync();

            if (dto.TiendasIds != null && dto.TiendasIds.Any())
            {
                var articuloTiendas = dto.TiendasIds.Select(tiendaId => new ArticuloTienda
                {
                    ArticuloId = articulo.Id,
                    TiendaId = tiendaId,
                    Fecha = DateTime.UtcNow
                });

                await _context.ArticuloTiendas.AddRangeAsync(articuloTiendas);
                await _context.SaveChangesAsync();
            }
        }

        // Logica de negocio para actualizar un articulo
        public async Task UpdateAsync(int id, ArticuloCreateDTO dto)
        {
            var articulo = await _context.Articulos
                .Include(a => a.ArticuloTienda)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (articulo == null)
            {
                throw new Exception("Articulo no encontrado");
            }

            articulo.Codigo = dto.Codigo;
            articulo.Descripcion = dto.Descripcion;
            articulo.Precio = dto.Precio;
            articulo.Imagen = dto.Imagen;
            articulo.Stock = dto.Stock;

            if (dto.TiendasIds != null)
            {
                var tiendasActuales = articulo.ArticuloTienda!.Select(at => at.TiendaId).ToList();
                var nuevasTiendas = dto.TiendasIds;
                var tiendasAEliminar = tiendasActuales.Except(nuevasTiendas).ToList();
                var tiendasAAgregar = nuevasTiendas.Except(tiendasActuales).ToList();

                if (tiendasAEliminar.Any())
                {
                    var relacionesEliminar = articulo.ArticuloTienda
                        .Where(at => tiendasAEliminar.Contains(at.TiendaId))
                        .ToList();

                    _context.ArticuloTiendas.RemoveRange(relacionesEliminar);
                }

                foreach (var tiendaId in tiendasAAgregar)
                {
                    var relacionNueva = new ArticuloTienda
                    {
                        ArticuloId = articulo.Id,
                        TiendaId = tiendaId,
                        Fecha = DateTime.UtcNow
                    };

                    await _context.ArticuloTiendas.AddAsync(relacionNueva);
                }
            }

            await _context.SaveChangesAsync();
        }

        // Logica de negocio para eliminar un articulo
        public async Task DeleteAsync(int id)
        {
            var articulo = await _context.Articulos.FindAsync(id);

            if (articulo != null)
            {
                _context.Articulos.Remove(articulo);
                await _context.SaveChangesAsync();
            }
        }
    }
}
