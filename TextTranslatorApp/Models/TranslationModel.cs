namespace TextTranslatorApp.Models
{
    public class TranslationModel
    {
        public string SourceText { get; set; } = string.Empty;
        public string TranslatedText { get; set; } = string.Empty;
        public string SourceLang { get; set; } = "en";
        public string TargetLang { get; set; } = "ru";
        public string? ErrorMessage { get; set; }
    }

    public class HistoryItem
    {
        public string SourceText { get; set; } = string.Empty;
        public string TranslatedText { get; set; } = string.Empty;
        public string SourceLang { get; set; } = string.Empty;
        public string TargetLang { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public class TranslationPageModel
    {
        public TranslationModel Translation { get; set; } = new();
        public List<HistoryItem> History { get; set; } = new();
    }
}