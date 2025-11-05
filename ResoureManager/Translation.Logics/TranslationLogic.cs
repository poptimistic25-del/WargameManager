using Translation.Interfaces;
using Translations.Entities;
using Translations.Interfaces;
using Translations.Ropositories;

namespace Translation.Logics
{
    public class TranslationLogic : ITranslationLogic
    {
        IClassifierRepository repository;
        public TranslationLogic()
        {
            repository = new TranslationRepository();
            
        }
        public Task<List<Classifier>> GetAllAsync(CancellationToken ct = default)
        {
            return repository.GetAllAsync(ct);
        }

        public Task<Classifier?> GetByKeyAsync(string key, CancellationToken ct = default)
        {
            return repository.GetByKeyAsync(key, ct);
        }

        public Task UpdateAsync(Classifier item, CancellationToken ct = default)
        {
            return repository.UpdateAsync(item, ct);
        }
    }
}
