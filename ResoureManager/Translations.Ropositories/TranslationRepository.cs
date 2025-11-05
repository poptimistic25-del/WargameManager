using System.Text.Json;
using Translation.Interfaces;
using Translations.Entities;

namespace Translations.Ropositories
{
    public class TranslationRepository : IClassifierRepository
    {
        private readonly string _filePath = "E:\\Translations.json";
        private List<Classifier> _classifiers = new List<Classifier>();

        public Task<List<Classifier>> GetAllAsync(CancellationToken ct = default)
        {
            if (_classifiers.Count == 0)
            {
                _classifiers = LoadFromFile<List<Classifier>>(_filePath);
            }
            return Task.FromResult(_classifiers);
        }

        public Task<Classifier?> GetByKeyAsync(string key, CancellationToken ct = default)
        {
            if (_classifiers.Count == 0)
            {
                _classifiers = LoadFromFile<List<Classifier>>(_filePath);
            }
            var classifier = _classifiers.FirstOrDefault(c => c.Key == key);
            return Task.FromResult(classifier);
        }

        public Task UpdateAsync(Classifier item, CancellationToken ct = default)
        {
            if (_classifiers.Any(i => i.Key == item.Key))
            {
                var index = _classifiers.IndexOf(_classifiers.FirstOrDefault(i => i.Key == item.Key));
                _classifiers[index] = item;
            }
            else
            {
                _classifiers.Add(item);
            }

            SaveToFile(_classifiers, _filePath);
            return Task.CompletedTask;
        }

        public string SerializeToJson<T>(T obj)
        {
            return JsonSerializer.Serialize(obj);
        }

        public T DeserializeFromJson<T>(string json)
        {
            return JsonSerializer.Deserialize<T>(json);
        }

        public void SaveToFile<T>(T obj, string filePath)
        {
            var json = SerializeToJson(obj);

            using (var writer = new StreamWriter(filePath))
            {
                writer.Write(json);
            }
        }

        public T LoadFromFile<T>(string filePath)
        {
            using (var reader = new StreamReader(filePath))
            {
                var json = reader.ReadToEnd();
                return DeserializeFromJson<T>(json);
            }
        }
    }
}
