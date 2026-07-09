using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyDoAn.Data;
using QuanLyDoAn.Models;

namespace QuanLyDoAn.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class SemesterController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SemesterController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Semester
        public async Task<IActionResult> Index()
        {
            var semesters = await _context.Semesters
                .OrderByDescending(s => s.StartDate)
                .ToListAsync();

            return View(semesters);
        }

        // GET: /Admin/Semester/Create
        public IActionResult Create()
        {
            return View();
        }
         
        // POST: /Admin/Semester/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Semester semester)
        {
            if (!ModelState.IsValid)
            {
                return View(semester);
            }

            string semesterName = semester.Name.Trim();
            bool exists = await _context.Semesters
                .AnyAsync(s => s.Name.ToLower() == semesterName.ToLower());

            if (exists)
            {
                ModelState.AddModelError(nameof(semester.Name), "Tên học kỳ đã tồn tại.");
                return View(semester);
            }

            semester.CreatedAt = DateTime.Now;

            try
            {
                _context.Semesters.Add(semester);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Thêm học kỳ thành công.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError("", "Có lỗi xảy ra khi lưu dữ liệu.");
                return View(semester);
            }
        }



    }
 }
