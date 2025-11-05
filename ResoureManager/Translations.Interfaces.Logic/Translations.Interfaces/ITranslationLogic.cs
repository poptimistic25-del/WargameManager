using Translations.Entities;

namespace Translations.Interfaces
{
    public interface ITranslationLogic
    {
        Task<List<Classifier>> GetAllAsync(CancellationToken ct = default);
        Task<Classifier?> GetByKeyAsync(string key, CancellationToken ct = default);
        Task UpdateAsync(Classifier item, CancellationToken ct = default);
    }
}
