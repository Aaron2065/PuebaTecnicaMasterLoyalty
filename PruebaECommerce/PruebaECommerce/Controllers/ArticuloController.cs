using Bussiness.DTOs;
using Bussiness.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PruebaECommerce.Controllers
{
    [ApiController]
    [Route("api/v1/articulos")]
    public class ArticuloController : ControllerBase
    {
        private readonly IArticuloService _articuloService;

        // Inyeccion del servicio de Articulos
        public ArticuloController(IArticuloService articuloService)
        {
            _articuloService = articuloService;
        }


        // Metodo para obtener todos los articulos
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var articulos = await _articuloService.GetAllAsync();
            return Ok(articulos);
        }

        // Metodo para obtener un articulo asociado a una tienda
        [HttpGet("por-tienda/{tiendaId}")]
        public async Task<IActionResult> GetByTienda(int tiendaId)
        {
            var articulos = await _articuloService.GetByTiendaAsync(tiendaId);
            return Ok(articulos);
        }

        // Metodo para agregar un articulo y asociarlo a una tienda
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] ArticuloCreateDTO dto)
        {
            if (dto.ImagenArchivo != null)
            {
                using var ms = new MemoryStream();
                await dto.ImagenArchivo.CopyToAsync(ms);
                var bytes = ms.ToArray();
                dto.Imagen = Convert.ToBase64String(bytes);
            }

            await _articuloService.AddAsync(dto);
            return Ok(new { message = "Articulo creado exitosamente" });
        }

        // Metodo para actualizar un articulo
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] ArticuloCreateDTO dto)
        {
            if (dto.ImagenArchivo != null)
            {
                using var ms = new MemoryStream();
                await dto.ImagenArchivo.CopyToAsync(ms);
                var bytes = ms.ToArray();
                dto.Imagen = Convert.ToBase64String(bytes);
            }

            await _articuloService.UpdateAsync(id, dto);
            return Ok(new { message = "Articulo actualizado correctamente" });
        }

        // Metodo para eliminar un articulo
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _articuloService.DeleteAsync(id);
            return Ok();
        }
    }
}
