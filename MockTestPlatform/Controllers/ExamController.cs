using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MockTestPlatform.Data;

namespace MockTestPlatform.Controllers
{
    public class ExamController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ExamController(ApplicationDbContext context)
        {
            _context = context;
        }

        [Route("exam/{slug}")]
        public async Task<IActionResult> Details(string slug)
        {
            var exam = await _context.Exams
                .Include(e => e.MockTests)
                .Include(e => e.Category)
                .FirstOrDefaultAsync(e => e.Slug == slug);

            if (exam == null)
                return NotFound();

            return View(exam);
        }

        [Route("test-instruction/{id}")]
        public async Task<IActionResult> TestInstruction(int id)
        {
            var mockTest = await _context.MockTests
                .Include(m => m.Exam)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (mockTest == null)
                return NotFound();

            return View(mockTest);
        }
    }
}
