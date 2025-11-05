namespace Translations.Entities
{
    public class TranslationItem
    {
        public string Lang { get; set; }
        public string Value { get; set; }

        public TranslationItem() { }

        public TranslationItem(string lang, string value)
        {
            Lang = lang;
            Value = value;
        }
    }
}
