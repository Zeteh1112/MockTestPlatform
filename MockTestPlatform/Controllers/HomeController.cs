using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MockTestPlatform.Data;
using MockTestPlatform.Models;

namespace MockTestPlatform.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new HomeViewModel
            {
                Categories = await _context.ExamCategories
                    .Include(c => c.Exams)
                    .ToListAsync(),

                UpcomingExams = await _context.UpcomingExams
                    .Take(17)
                    .ToListAsync(),

                PopularMockTests = await _context.MockTests
                    .Where(m => m.IsPopular)
                    .OrderByDescending(m => m.Attempts)
                    .Take(10)
                    .Include(m => m.Exam)
                    .ToListAsync(),

                Statistics = new Dictionary<string, int>
                {
                    { "MockTestsAttempted", 1000000 },
                    { "QuestionsAttempted", 102500000 },
                    { "MonthlyVisitors", 800000 },
                    { "TotalMockTests", 10000 }
                }
            };

            return View(viewModel);
        }
    }
}
