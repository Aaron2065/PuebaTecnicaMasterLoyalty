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
    public class ClienteService : IClienteService
    {
        private readonly ApplicationDbContext _context;

        // Inyeccion del DbContext
        public ClienteService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Logica de negocio para obtener todos los clientes
        public async Task<IEnumerable<ClienteReadDTO>> GetAllAsync()
        {
            return await _context.Clientes
                .Include(c => c.ClienteArticulos!)
                    .ThenInclude(ca => ca.Articulo)
                .Select(c => new ClienteReadDTO
                {
                    Id = c.Id,
                    Nombre = c.Nombre,
                    Apellidos = c.Apellidos,
                    Direccion = c.Direccion,

                    Articulos = c.ClienteArticulos!
                        .Select(ca => new ClienteArticuloReadDTO
                        {
                            ArticuloId = ca.ArticuloId,
                            ArticuloDescripcion = ca.Articulo!.Descripcion,
                            Fecha = ca.Fecha
                        })
                        .ToList()
                })
                .ToListAsync();
        }

        // Logica de negocio para obtener los articulos asociados a un cliente
        public async Task<IEnumerable<ClienteArticuloReadDTO>> GetArticulosByClienteAsync(int clienteId)
        {
            return await _context.ClienteArticulos
                .Where(ca => ca.ClienteId == clienteId)
                .Include(ca => ca.Articulo)
                .Select(ca => new ClienteArticuloReadDTO
                {
                    ArticuloId = ca.ArticuloId,
                    ArticuloDescripcion = ca.Articulo!.Descripcion,
                    Codigo = ca.Articulo.Codigo,
                    Precio = ca.Articulo.Precio,
                    Imagen = ca.Articulo.Imagen,
                    Fecha = ca.Fecha
                })
                .ToListAsync();
        }

        // Logica de negocio para crear un cliente
        public async Task AddAsync(ClienteCreateDTO dto)
        {
            var cliente = new Cliente
            {
                Nombre = dto.Nombre,
                Apellidos = dto.Apellidos,
                Direccion = dto.Direccion
            };

            await _context.Clientes.AddAsync(cliente);
            await _context.SaveChangesAsync();

            if (dto.ArticulosIds != null && dto.ArticulosIds.Any())
            {
                var clienteArticulos = dto.ArticulosIds.Select(articuloId => new ClienteArticulo
                {
                    ClienteId = cliente.Id,
                    ArticuloId = articuloId,
                    Fecha = DateTime.UtcNow
                });

                await _context.ClienteArticulos.AddRangeAsync(clienteArticulos);
                await _context.SaveChangesAsync();
            }
        }

        // Logica de negocio para asociar un articulo a un cliente
        public async Task<Cliente> AsociarArticuloAsync(int clienteId, int articuloId)
        {
            var cliente = await _context.Clientes
                .Include(c => c.ClienteArticulos)
                .FirstOrDefaultAsync(c => c.Id == clienteId);

            if (cliente == null)
                throw new Exception("Cliente no encontrado.");

            bool yaExiste = cliente.ClienteArticulos!.Any(ca => ca.ArticuloId == articuloId);
            if (!yaExiste)
            {
                cliente.ClienteArticulos!.Add(new ClienteArticulo
                {
                    ClienteId = clienteId,
                    ArticuloId = articuloId,
                    Fecha = DateTime.UtcNow
                });

                await _context.SaveChangesAsync();
            }

            return cliente;
        }

        // // Logica de negocio para actualizar un cliente
        public async Task UpdateAsync(int id, ClienteCreateDTO dto)
        {
            var cliente = await _context.Clientes
                .Include(c => c.ClienteArticulos)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cliente == null)
            {
                throw new Exception("Cliente no encontrado.");
            }
            
            cliente.Nombre = dto.Nombre;
            cliente.Apellidos = dto.Apellidos;
            cliente.Direccion = dto.Direccion;

            if (dto.ArticulosIds != null)
            {
                var articulosActuales = cliente.ClienteArticulos!.Select(ca => ca.ArticuloId).ToList();
                var articulosAEliminar = articulosActuales.Except(dto.ArticulosIds).ToList();
                var articulosANuevos = dto.ArticulosIds.Except(articulosActuales).ToList();

                if (articulosAEliminar.Any())
                {
                    var relacionesEliminar = cliente.ClienteArticulos!
                        .Where(ca => articulosAEliminar.Contains(ca.ArticuloId))
                        .ToList();

                    _context.ClienteArticulos.RemoveRange(relacionesEliminar);
                }

                foreach (var articuloId in articulosANuevos)
                {
                    var nuevaRelacion = new ClienteArticulo
                    {
                        ClienteId = cliente.Id,
                        ArticuloId = articuloId,
                        Fecha = DateTime.UtcNow
                    };

                    _context.ClienteArticulos.Add(nuevaRelacion);
                }
            }

            await _context.SaveChangesAsync();
        }

        // Logica de negocio para eliminar un cliente
        public async Task DeleteAsync(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);

            if (cliente != null)
            {
                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();
            }
        }

        // Logica de negocio para eliminar un solo articulo de un cliente
        public async Task EliminarArticulosClienteAsync(int clienteId)
        {
            var clienteArticulos = _context.ClienteArticulos.Where(ca => ca.ClienteId == clienteId);
            _context.ClienteArticulos.RemoveRange(clienteArticulos);
            await _context.SaveChangesAsync();
        }

        // Logica de negocio para eliminar todos los articulos asociados a un cliente
        // Este metodo me ayuda a:
        // 1.- Desde Angular, dar clic en vaciar la lista del carrito
        // 2.- Dar clic en finalizar compra y simular que se realizo la compra
        public async Task EliminarArticuloClienteAsync(int clienteId, int articuloId)
        {
            var clienteArticulo = await _context.ClienteArticulos
                .FirstOrDefaultAsync(ca => ca.ClienteId == clienteId && ca.ArticuloId == articuloId);

            if (clienteArticulo == null)
                throw new Exception("El artículo no está asociado al cliente.");

            _context.ClienteArticulos.Remove(clienteArticulo);
            await _context.SaveChangesAsync();
        }

    }
}
