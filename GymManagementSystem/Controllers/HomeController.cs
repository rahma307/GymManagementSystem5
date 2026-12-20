using GymManagementSystem.Models;
using GymManagementSystem.Service.Contract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace GymManagementSystem.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IAnalyticalService _analyticalService;

        public HomeController(ILogger<HomeController> logger , IAnalyticalService analyticalService)
        {
            _logger = logger;
            _analyticalService = analyticalService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var analytics = await _analyticalService.GetAnalyticsAsync(ct);
            return View(analytics);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
