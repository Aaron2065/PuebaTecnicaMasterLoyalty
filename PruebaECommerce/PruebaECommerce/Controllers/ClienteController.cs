using Bussiness.DTOs;
using Bussiness.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PruebaECommerce.Controllers
{
    [ApiController]
    [Route("api/v1/clientes")]
    public class ClienteController : ControllerBase
    {
        private readonly IClienteService _clienteService;

        // Injección del servicio Cliente
        public ClienteController(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }


        // Metodo para obtener todos los clientes
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var clientes = await _clienteService.GetAllAsync();
            return Ok(clientes);
        }

        // Metodo para obtener los articulos por cliente
        [HttpGet("{clienteId}/articulos")]
        public async Task<IActionResult> GetArticulosByCliente(int clienteId)
        {
            var articulos = await _clienteService.GetArticulosByClienteAsync(clienteId);
            return Ok(articulos);
        }

        // Metodo para dar de alta un cliente
        [HttpPost]
        public async Task<IActionResult> Create(ClienteCreateDTO dto)
        {
            await _clienteService.AddAsync(dto);
            return Ok();
        }

        // Metodo para dar asociar un articulo a un cliente
        [HttpPost("{clienteId}/articulos/{articuloId}")]
        public async Task<IActionResult> AsociarArticulo(int clienteId, int articuloId)
        {
            var cliente = await _clienteService.AsociarArticuloAsync(clienteId, articuloId);
            return Ok(cliente);
        }

        // Metodo para actualizar un cliente
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ClienteCreateDTO dto)
        {
            await _clienteService.UpdateAsync(id, dto);
            return Ok();
        }

        // Metodo para eliminar un cliente
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _clienteService.DeleteAsync(id);
            return Ok();
        }

        // Metodo para eliminar un solo articulo asociado a un cliente
        [HttpDelete("{clienteId}/articulos")]
        public async Task<IActionResult> EliminarArticulosCliente(int clienteId)
        {
            await _clienteService.EliminarArticulosClienteAsync(clienteId);
            return Ok();
        }

        // Metodo para eliminar todos los articulos asociados a un cliente
        // Este metodo me ayuda a:
        // 1.- Desde Angular, dar clic en vaciar la lista del carrito
        // 2.- Dar clic en finalizar compra y simular que se realizo la compra
        [HttpDelete("{clienteId}/articulos/{articuloId}")]
        public async Task<IActionResult> EliminarArticuloCliente(int clienteId, int articuloId)
        {
            await _clienteService.EliminarArticuloClienteAsync(clienteId, articuloId);
            return Ok(new { mensaje = "Artículo eliminado correctamente del cliente." });
        }

    }
}
