using Bussiness.DTOs;
using Bussiness.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PruebaECommerce.Controllers
{
    [ApiController]
    [Route("api/v1/tiendas")]
    public class TiendaController : ControllerBase
    {
        public readonly ITiendaService _tiendaService;

        // Inyeccion del servicio de Tienda
        public TiendaController(ITiendaService tiendaService)
        {
            _tiendaService = tiendaService;
        }

        // Metodo para obtener todas las tiendas
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var tiendas = await _tiendaService.GetAllAsync();
            return Ok(tiendas);
        }

        // Metodo para crear una tienda
        [HttpPost]
        public async Task<IActionResult> Create(TiendaCreateDTO dto)
        {
            await _tiendaService.AddAsync(dto);
            return Ok();
        }

        // Metodo para actualizar una tienda
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TiendaCreateDTO dto)
        {
            await _tiendaService.UpdateAsync(id, dto);
            return Ok();
        }

        // Metodo para eliminar una tienda
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _tiendaService.DeleteAsync(id);
            return Ok();
        }
    }
}
