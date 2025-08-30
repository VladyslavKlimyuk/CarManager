using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Globalization;

namespace CarManager.API.ViewComponents
{
    public class LanguageSelectorViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var currentCulture = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

            var languages = new SelectList(new[]
            {
                new { Value = "en", Text = "English" },
                new { Value = "ru", Text = "Русский" },
                new { Value = "uk", Text = "Українська" }
            }, "Value", "Text", currentCulture);

            ViewBag.Languages = languages;

            return View();
        }
    }
}
