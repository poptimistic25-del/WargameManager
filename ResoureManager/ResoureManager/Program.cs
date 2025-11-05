using Translation.Logics;
using Translations.Entities;

TranslationLogic logic = new TranslationLogic();
await logic.UpdateAsync(new Classifier
{
    Key = "TestKey",
    Translations = new List<TranslationItem>
    {
        new TranslationItem { Lang = "en", Value = "Test Value in English" },
        new TranslationItem { Lang = "fr", Value = "Valeur de test en français" }
    }
});

var classifier = await logic.GetByKeyAsync("TestKey");
for (var i = 0; i < classifier.Translations.Count; i++)
{
    Console.WriteLine($"Lang: {classifier.Translations[i].Lang}, Value: {classifier.Translations[i].Value}");
}