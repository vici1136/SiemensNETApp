using System.Text.Json;
using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Repositories;

public class GradeRepository : IGradeReader
{
    private readonly HttpClient _httpClient;
    
    // COPIAZĂ AICI LINK-UL COMPLET DIN PDF:
    private const string _externalApiUrl = "https://gist.githubusercontent.com/ArdeleanTudor/8ea407832cd9794960e0e6bbd1319f6e/raw/145";

    public GradeRepository(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<Grade>> GetAllAsync()
    {
        try
        {
            var response = await _httpClient.GetStringAsync(_externalApiUrl);
            var grades = JsonSerializer.Deserialize<List<Grade>>(response, new JsonSerializerOptions 
            { 
                PropertyNameCaseInsensitive = true 
            });
            
            return grades ?? new List<Grade>();
        }
        catch
        {
            return new List<Grade>();
        }
    }

    public async Task<Grade?> GetByIdAsync(int id)
    {
        var grades = await GetAllAsync();
        return grades.FirstOrDefault(g => g.Id == id);
    }
}