using GaleriaDeFotos.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace GaleriaDeFotos.Controllers
{
    [Route("api/fotos")]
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
        [HttpGet("album/{albumId}")]
        public async Task<IActionResult> GetAlbum(int albumId) {
            if (albumId < 1 || albumId > 100)
            {
                return BadRequest(new
                {
                    mensaje = "El albumId proporcionado no es valido",
                    sugerencia = "EL albumId debe estar entre el 1 y 100"
                });
            }
            var response = await _httpClient.GetAsync($"photos?albumId={albumId}");
          
            if (!response.IsSuccessStatusCode)
                return NotFound($"Album {albumId} no existe");

            var json = await response.Content.ReadAsStringAsync();
            var photos = JsonSerializer.Deserialize<List<Photo>>(json,
                         new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (photos == null || !photos.Any())
                return NotFound($"El album {albumId} no tiene ninguna foto");

            return Ok(new
            {
                albumId = albumId,
                totalFotos = photos.Count,
                fotos = photos.Select(f => new
                {
                    id = f.Id,
                    titulo = f.Title,
                    albumId = f.AlbumId,
                    url = f.Url, 
                    urlMiniatura = f.ThumbnailUrl, 
                    tamanio = "Completa"
                })
            });
        }

        //GET: api/fotos/buscar?palabra={texto}
        [HttpGet("buscar")]
        public async Task<IActionResult> GetPhoto([FromQuery] string palabra)
        {
            if (string.IsNullOrWhiteSpace(palabra))
                return BadRequest("No hay ninguna palabra a buscar");

            var response = await _httpClient.GetAsync("photos");
            if (!response.IsSuccessStatusCode)
                return NotFound($"Photo {palabra} no esxite");

            var json = await response.Content.ReadAsStringAsync();
            var photos = JsonSerializer.Deserialize<List<Photo>>(json,
                         new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var encontradas = photos.Where(f => f.Title.Contains(palabra, StringComparison.OrdinalIgnoreCase)).ToList();

            var totalEncontradas = encontradas.Count;

            var limitadas = encontradas.Take(20).Select(f => new
            {
                id = f.Id,
                titulo = f.Title,
                tituloDestacado = f.Title.Replace(palabra, $"**{palabra}**", StringComparison.OrdinalIgnoreCase),
                albumId = f.AlbumId,
                miniatura = f.ThumbnailUrl
            });

           return Ok(new
            {
                palabraBuscada = palabra,
                totalEncontradas = totalEncontradas,
                totalMostradas = limitadas.Count(),
                fotos = limitadas
            });
        }
    }
}
