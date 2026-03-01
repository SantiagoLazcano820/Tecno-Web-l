using GaleriaDeFotos.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace GaleriaDeFotos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PhotosController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        public PhotosController(HttpClient httpClient)
        {
            _httpClient = new();
            _httpClient.BaseAddress = new Uri("https://jsonplaceholder.typicode.com");
        }

        //GET: api/fotos/album/{albumId}
        [HttpGet("buscarAlbum/{albumId}")]
        public async Task<IActionResult> GetAlbum(int albumId) {
            if (albumId < 1 || albumId > 100)
            {
                return BadRequest(new
                {
                    mensaje = "El albumId proporcionado no es valido",
                    sugerencia = "EL albumId debe estar entre el 1 y 100"
                });
                var response = await _httpClient.GetAsync($"fotos/{albumId}");

                if (!response.IsSuccessStatusCode)
                    return StatusCode((int)response.StatusCode);

                var album = await response.Content.ReadAsStringAsync();
                var fotos = JsonSerializer.Deserialize<List<Photo>>(album,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (fotos == null || !fotos.Any())
                {
                    return NotFound(new
                    {
                        mensaje = $"No se encontraron fotos para el álbum {albumId}"
                    });
                }

                var resultado = new
                {
                    albumId = albumId,
                    totalFotos = fotos.Count,
                    fotos = fotos.Select(f => new
                    {
                        id = f.Id,
                        titulo = f.Title,
                        albumId = f.AlbumId,
                        url = f.Url,
                        urlMiniatura = f.ThumbnailUrl,
                        tamanio = "Completa"
                    })
                };
                return Ok(resultado);
            }
        }

        //GET: api/fotos/buscar?palabra={texto}
        [HttpGet("buscarFoto")]


    }
}
