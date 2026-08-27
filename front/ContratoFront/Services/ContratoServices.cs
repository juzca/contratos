using ContratoFront.DTO;
using ContratoFront.Models;
using System.Net.Http.Headers;

namespace ContratoFront.Services
{
    public class ContratoServices
    {
        private readonly HttpClient _httpClient;
        public ContratoServices(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            var baseUrl = configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5172/";
            _httpClient.BaseAddress = new Uri(baseUrl);
        }

        public async Task<List<ContratoModel>> ObtenerContratosAsync(string? proveedor, int? estado, DateTime? desde, DateTime? hasta)
        {
            var query = $"?proveedor={proveedor}&estado={estado}&desde={desde:yyyy-MM-dd}&hasta={hasta:yyyy-MM-dd}";
            var response = await _httpClient.GetAsync($"api/Contrato{query}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<ContratoModel>>() ?? new List<ContratoModel>();
            }
            return new List<ContratoModel>();
        }

        public async Task<bool> CrearContratoAsync(ContratoCreacionModel model, IFormFile archivo)
        {
            using var content = new MultipartFormDataContent();
            content.Add(new StringContent(model.Proveedor ?? ""), "Proveedor");
            content.Add(new StringContent(model.Monto.ToString()), "Monto");
            content.Add(new StringContent(model.FechaInicio.ToString("yyyy-MM-dd")), "FechaInicio");
            content.Add(new StringContent(model.FechaVencimiento.ToString("yyyy-MM-dd")), "FechaVencimiento");
            content.Add(new StringContent(model.Estado.ToString()), "Estado");
            content.Add(new StringContent(model.Descripcion ?? ""), "Descripcion");

            if (archivo != null)
            {
                var fileContent = new StreamContent(archivo.OpenReadStream());
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(archivo.ContentType);
                content.Add(fileContent, "archivo", archivo.FileName);
            }

            var response = await _httpClient.PostAsync("api/Contrato", content);
            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                throw new Exception($"Error API (500): {errorBody}");
            }
            return response.IsSuccessStatusCode;
        }
        public async Task<(byte[]? bytes, string contentType, string fileName)?> DescargarArchivoAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/Contrato/{id}/archivo");

            if (response.IsSuccessStatusCode)
            {
                var bytes = await response.Content.ReadAsByteArrayAsync();
                var contentType = response.Content.Headers.ContentType?.ToString() ?? "application/pdf";
                var fileName = response.Content.Headers.ContentDisposition?.FileNameStar
                            ?? response.Content.Headers.ContentDisposition?.FileName
                            ?? "contrato.pdf";

                return (bytes, contentType, fileName.Trim('"'));
            }

            return null;
        }
        public async Task<string?> LoginAsync(string email, string password)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/login", new { Email = email, Password = password });
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<LoginResult>();
                return result?.Token;
            }
            return null;
        }
    }
}
