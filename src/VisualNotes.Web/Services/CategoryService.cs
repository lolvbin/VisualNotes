using System.Net.Http.Json;
using VisualNotes.Shared;

namespace VisualNotes.Web.Services;

public class CategoryService
{
    private readonly HttpClient _http;

    public CategoryService(HttpClient http)
    {
        _http = http;
    }

    // GET: api/categories
    public async Task<List<CategoryDto>> GetCategoriesAsync()
    {
        var result = await _http.GetFromJsonAsync<List<CategoryDto>>("api/categories");
        return result ?? new List<CategoryDto>();
    }

    // GET: api/categories/{id}/usage
    public async Task<int> GetCategoryUsageAsync(int id)
    {
        var result = await _http.GetFromJsonAsync<CategoryUsageResponse>($"api/categories/{id}/usage");
        return result?.ActiveNotesCount ?? 0;
    }

    // POST: api/categories
    public async Task<bool> CreateCategoryAsync(CategoryDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/categories", dto);
        return response.IsSuccessStatusCode;
    }

    // PUT: api/categories/{id}
    public async Task<bool> UpdateCategoryAsync(CategoryDto dto)
    {
        var response = await _http.PutAsJsonAsync($"api/categories/{dto.Id}", dto);
        return response.IsSuccessStatusCode;
    }

    // DELETE: api/categories/{id}?reassignToCategoryId=X
    public async Task<bool> DeleteCategoryAsync(int id, int? reassignToCategoryId = null)
    {
        var url = $"api/categories/{id}";
        if (reassignToCategoryId.HasValue)
        {
            url += $"?reassignToCategoryId={reassignToCategoryId.Value}";
        }

        var response = await _http.DeleteAsync(url);
        return response.IsSuccessStatusCode;
    }
}

// Classe auxiliar local para deserializar o JSON da contagem
public class CategoryUsageResponse
{
    public int ActiveNotesCount { get; set; }
}