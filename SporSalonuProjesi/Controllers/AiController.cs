using Microsoft.AspNetCore.Mvc;
using SporSalonuProjesi.Models;
using SporSalonuProjesi.Service;

namespace SporSalonuProjesi.Controllers
{
    public class AiController : Controller
    {
        private readonly IAIRecommendationService _aiService;
        private readonly ILogger<AiController> _logger;

        public AiController(
            IAIRecommendationService aiService,
            ILogger<AiController> logger)
        {
            _aiService = aiService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new AIRecommendationViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GetRecommendation(AIRecommendationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            try
            {
                _logger.LogInformation("AI öneri talebi başladı. Tip: {Type}", model.RecommendationType);

                // Egzersiz önerisi al
                if (model.RecommendationType == "workout" || model.RecommendationType == "both")
                {
                    _logger.LogInformation("Egzersiz önerisi isteniyor...");
                    model.WorkoutRecommendation = await _aiService.GetWorkoutRecommendationAsync(
                        model.Height,
                        model.Weight,
                        model.BodyType,
                        model.FitnessGoal
                    );
                    _logger.LogInformation("Egzersiz önerisi alındı");
                }

                // Diyet planı al
                if (model.RecommendationType == "diet" || model.RecommendationType == "both")
                {
                    _logger.LogInformation("Diyet planı isteniyor...");
                    model.DietRecommendation = await _aiService.GetDietPlanAsync(
                        model.Height,
                        model.Weight,
                        model.BodyType,
                        model.FitnessGoal
                    );
                    _logger.LogInformation("Diyet planı alındı");
                }

                // Fotoğraf analizi (eğer yüklendiyse)
                if (model.BodyImage != null && model.BodyImage.Length > 0)
                {
                    _logger.LogInformation("Fotoğraf analizi isteniyor...");
                    try
                    {
                        model.ImageAnalysis = await _aiService.AnalyzeBodyImageAsync(
                            model.BodyImage,
                            model.FitnessGoal
                        );
                        _logger.LogInformation("Fotoğraf analizi tamamlandı");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Fotoğraf analizi başarısız oldu, devam ediliyor");
                        model.ImageAnalysis = "Fotoğraf analizi şu anda kullanılamıyor. Diğer önerileriniz hazırlandı.";
                    }
                }

                TempData["SuccessMessage"] = "AI önerileri başarıyla oluşturuldu!";
                return View("Results", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AI öneri oluşturma hatası. Detay: {Message}", ex.Message);

                // Detaylı hata mesajı
                var errorMessage = $"Öneriler oluşturulurken bir hata oluştu: {ex.Message}";

                if (ex.InnerException != null)
                {
                    errorMessage += $" | İç hata: {ex.InnerException.Message}";
                }

                ModelState.AddModelError("", errorMessage);
                return View("Index", model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GenerateFutureImage(string currentDescription, string targetGoal, int timeframe)
        {
            try
            {
                _logger.LogInformation("Gelecek görsel oluşturma talebi");

                var imageUrl = await _aiService.GenerateFutureBodyImageAsync(
                    currentDescription,
                    targetGoal,
                    timeframe
                );

                return Json(new { success = true, imageUrl });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Gelecek vücut görseli oluşturma hatası");
                return Json(new { success = false, message = $"Görsel oluşturulamadı: {ex.Message}" });
            }
        }
    }
}