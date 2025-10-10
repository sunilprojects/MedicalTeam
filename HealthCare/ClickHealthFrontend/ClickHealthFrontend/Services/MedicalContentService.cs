using ClickHealthFrontend.Models;
using Microsoft.AspNetCore.Components.Forms;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Web;
using static System.Net.WebRequestMethods;

namespace ClickHealthFrontend.Services
{
    public class MedicalContentService
    {
        private readonly HttpClient _httpClient;

        public MedicalContentService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> UploadContentAsync(MedicalContentUploadDto dto)
        {
            using var content = new MultipartFormDataContent();

            var stream = dto.File.OpenReadStream(maxAllowedSize: 50 * 1024 * 1024);
            content.Add(new StreamContent(stream)
            {
                Headers = { ContentType = new MediaTypeHeaderValue(dto.File.ContentType) }
            }, "File", dto.File.Name);

            content.Add(new StringContent(dto.Title), "Title");
            content.Add(new StringContent(dto.Therapy), "Therapy");
            content.Add(new StringContent(dto.Language), "Language");
            content.Add(new StringContent(dto.Description), "Description");
            content.Add(new StringContent(dto.ContentType), "ContentType");
            content.Add(new StringContent(dto.UploadedBy), "UploadedBy");
            content.Add(new StringContent(dto.ExpiryDate.ToString("o")), "ExpiryDate");

            var response = await _httpClient.PostAsync("api/MedicalContent/upload", content);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsStringAsync();
        }

        public async Task<List<MedicalContentList>> GetContentsByStatusAsync(string status)
        {
            var query = HttpUtility.ParseQueryString(string.Empty);
            query["status"] = status;

            var uri = $"api/medicalcontent?{query}";
            return await _httpClient.GetFromJsonAsync<List<MedicalContentList>>(uri);
        }


    }
}
