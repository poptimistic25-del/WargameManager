
namespace Translations.Entities
{
    public class Classifier
    {
        public string Key { get; set; }
        public List<TranslationItem> Translations { get; set; } = new List<TranslationItem>();
    }
}
