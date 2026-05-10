using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Services;

public class GradeService : IGradeService
{
    private readonly IGradeReader _repository;

    public GradeService(IGradeReader repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Grade>> GetTopPassingGradesAsync(int n)
    {
        var allGrades = await _repository.GetAllAsync();
        
        return allGrades
            .Where(g => g.IsActive && g.Value >= 5)
            .Take(n);
    }

    public async Task<Grade?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }
}