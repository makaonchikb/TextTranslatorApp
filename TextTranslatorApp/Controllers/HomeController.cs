using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using TextTranslatorApp.Models;
using TextTranslatorApp.Services;

namespace TextTranslatorApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly TranslationService _translationService;
        private const string HistoryKey = "TranslationHistory";

        public HomeController(TranslationService translationService)
        {
            _translationService = translationService;
        }

        private List<HistoryItem> GetHistory()
        {
            var json = HttpContext.Session.GetString(HistoryKey);
            return json == null ? new List<HistoryItem>()
                : JsonSerializer.Deserialize<List<HistoryItem>>(json) ?? new List<HistoryItem>();
        }

        private void SaveHistory(List<HistoryItem> history)
        {
            HttpContext.Session.SetString(HistoryKey, JsonSerializer.Serialize(history));
        }

        public IActionResult Index()
        {
            var model = new TranslationPageModel
            {
                History = GetHistory()
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Translate(TranslationModel translation)
        {
            var pageModel = new TranslationPageModel
            {
                Translation = translation
            };

            if (string.IsNullOrWhiteSpace(translation.SourceText))
            {
                translation.ErrorMessage = "Введите текст для перевода.";
                pageModel.History = GetHistory();
                return View("Index", pageModel);
            }

            try
            {
                translation.TranslatedText = await _translationService.TranslateAsync(
                    translation.SourceText,
                    translation.SourceLang,
                    translation.TargetLang
                );

                var history = GetHistory();
                history.Insert(0, new HistoryItem
                {
                    SourceText = translation.SourceText,
                    TranslatedText = translation.TranslatedText,
                    SourceLang = translation.SourceLang,
                    TargetLang = translation.TargetLang
                });

                if (history.Count > 10) history = history.Take(10).ToList();
                SaveHistory(history);
            }
            catch (Exception ex)
            {
                translation.ErrorMessage = $"Ошибка при переводе: {ex.Message}";
            }

            ModelState.Clear();
            pageModel.History = GetHistory();
            return View("Index", pageModel);
        }

        [HttpPost]
        public async Task<IActionResult> TranslateAjax([FromBody] TranslationModel translation)
        {
            if (string.IsNullOrWhiteSpace(translation.SourceText))
                return Json(new { success = false });

            try
            {
                var result = await _translationService.TranslateAsync(
                    translation.SourceText,
                    translation.SourceLang,
                    translation.TargetLang
                );
                return Json(new { success = true, translatedText = result });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult ClearHistory()
        {
            HttpContext.Session.Remove(HistoryKey);
            return RedirectToAction("Index");
        }
    }
}