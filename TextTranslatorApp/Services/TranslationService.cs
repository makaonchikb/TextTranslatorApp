using System.Text.Json;

namespace TextTranslatorApp.Services
{
    public class TranslationService
    {
        private readonly HttpClient _httpClient;

        public TranslationService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> TranslateAsync(string text, string sourceLang, string targetLang)
        {
            var langPair = sourceLang == "autodetect"
                ? $"autodetect|{targetLang}"
                : $"{sourceLang}|{targetLang}";

            var url = $"https://api.mymemory.translated.net/get?q={Uri.EscapeDataString(text)}&langpair={langPair}";

            HttpResponseMessage response;
            try
            {
                response = await _httpClient.GetAsync(url);
            }
            catch (Exception ex)
            {
                return $"Ошибка подключения: {ex.Message}";
            }

            if (!response.IsSuccessStatusCode)
                return $"Ошибка API: {response.StatusCode}";

            var json = await response.Content.ReadAsStringAsync();

            try
            {
                var doc = JsonDocument.Parse(json);
                var translated = doc.RootElement
                                    .GetProperty("responseData")
                                    .GetProperty("translatedText")
                                    .GetString();

                return translated ?? "Пустой ответ от API";
            }
            catch
            {
                return $"Не удалось разобрать ответ: {json}";
            }
        }
    }
}