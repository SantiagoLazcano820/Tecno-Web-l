using GaleriaDeFotos.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace GaleriaDeFotos.Controllers
{
    [Route("api/fotos")]
    [ApiController]
    public class ExtraPhotoController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions;

        public ExtraPhotoController()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://jsonplaceholder.typicode.com");
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        /*ENDPOINT 3: Foto Sorpresa*/
        [HttpGet("random")]
        public async Task<IActionResult> GetRandomPhoto()
        {
            try
            {

                var random = new Random();
                Photo? FoundPhoto = null;
                int attempts = 0;

            
                while (FoundPhoto == null && attempts < 3)
                {
                    attempts++;
                    int IdRandom = random.Next(1, 5001);

                
                    var response = await _httpClient.GetAsync($"photos/{IdRandom}");

                
                    if (response.IsSuccessStatusCode)
                    {
                        var jsonString = await response.Content.ReadAsStringAsync();
                        FoundPhoto = JsonSerializer.Deserialize<Photo>(jsonString, _jsonOptions);
                    }
                }

            
                if (FoundPhoto == null)
                {
                    return StatusCode(503, new { error = "Servicio no disponible ..." });
                }

            
                var ResponsePhoto = new RandomPhotoResponse
                {
                    Id = FoundPhoto.Id,
                    Title = FoundPhoto.Title,
                    AlbumId = FoundPhoto.AlbumId,
                    CompleteUrl = FoundPhoto.Url,
                    Miniature = FoundPhoto.ThumbnailUrl
                };

            
                return Ok(new
                {
                    message = "Foto del dia!!..",
                    Photo = ResponsePhoto,
                    suggestion = $"Tambien puede ser el album completo : /api/fotos/album/{ResponsePhoto.AlbumId}"
                });
            }
            catch( HttpRequestException ex)
            {
                return StatusCode(503, new { error = "No se pudo conectar con el servicio externo", detalle = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error interno del servidor" });
            }

            }




/*ENDPOINT 4: Resumen*/
        [HttpGet("album/{IdAlbum}/summary")]
        public async Task<IActionResult> GetSummaryAlbum(int IdAlbum)
        {
            try
            {

                if (IdAlbum < 1 || IdAlbum > 100)
                {
                    return BadRequest(new {
                        message = "El album no existe.",
                        suggestion = "El album debe estar entre 1 y 100."
                    });
                }

            
                var response = await _httpClient.GetAsync($"photos?albumId={IdAlbum}");
                if (!response.IsSuccessStatusCode)
                {
                    return NotFound($"El album {IdAlbum} no existe o no se pudo acceder.");
                }

                var jsonString = await response.Content.ReadAsStringAsync();
                var photos = JsonSerializer.Deserialize<List<Photo>>(jsonString, _jsonOptions);

                if (photos == null || !photos.Any())
                {
                    return NotFound($"El album {IdAlbum} no tiene ninguna foto.");
                }


                var summary = new SummaryAlbum
                {
                    AlbumId = IdAlbum,
                    TotalPhotos = photos.Count,
                    SamplesPhotos = photos.Take(5).Select(f => f.ThumbnailUrl).ToList(),
                    FirtsPhoto = photos.First().Url
                };

                return Ok(summary);

            }
            catch (HttpRequestException ex)
            {
                return StatusCode(503, new { error = "No se pudo conectar con el servicio externo", detalle = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error interno del servidor" });
            }
        }



    }


}

