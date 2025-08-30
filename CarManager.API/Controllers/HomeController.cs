using CarManager.API.Models;
using CarManager.API.Resources;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Diagnostics;
using System.Globalization;
using Microsoft.AspNetCore.Hosting;
using System.IO;

namespace CarManager.API.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IStringLocalizer<SharedResource> _localizer;
        private readonly IWebHostEnvironment _env;
        private const string PrivacyFileName = "privacy_policy.txt";

        public HomeController(ILogger<HomeController> logger, IStringLocalizer<SharedResource> _localizer, IWebHostEnvironment env)
        {
            this._logger = logger;
            this._localizer = _localizer;
            _env = env;
        }

        public IActionResult Index()
        {
            // Диагностика локализации
            Console.WriteLine($"CurrentCulture: {CultureInfo.CurrentCulture}");
            Console.WriteLine($"CurrentUICulture: {CultureInfo.CurrentUICulture}");
            Console.WriteLine($"Welcome (localizer): {_localizer["Welcome"]}");

            ViewData["Message"] = _localizer["Welcome"];
            return View();
        }

        public IActionResult Privacy()
        {
            var path = Path.Combine(_env.WebRootPath, PrivacyFileName);
            string policy = System.IO.File.Exists(path) ? System.IO.File.ReadAllText(path) : "Политика конфиденциальности не задана.";
            ViewBag.Policy = policy;
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
