using Translations.Entities;

namespace Translation.Interfaces
{
    public interface IClassifierRepository
    {
        Task<List<Classifier>> GetAllAsync(CancellationToken ct = default);
        Task<Classifier?> GetByKeyAsync(string key, CancellationToken ct = default);
        Task UpdateAsync(Classifier item, CancellationToken ct = default);
    }
}
