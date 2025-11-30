using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NguyenTuanDat_231220738.Models;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace NguyenTuanDat_231220738.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly QlsachContext _context;

        public HomeController(ILogger<HomeController> logger,QlsachContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public ActionResult LocSach(int? maLoai)
        {
            List<Sach> sachs = _context.Saches.Where(s => s.MaLoai==maLoai).ToList();
            return PartialView("NguyenTuanDat_Main",sachs);
        }
        // GET: Saches/Create
        public IActionResult Create()
        {
            ViewData["MaLoai"] = new SelectList(_context.LoaiSaches, "MaLoai", "TenLoai");
            return View();
        }

        // POST: Saches/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaSach,TenLoai,TenSach,GiaBan,AnhBia")] Sach sach)
        {
            if (ModelState.IsValid)
            {
                _context.Add(sach);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["MaLoai"] = new SelectList(_context.LoaiSaches, "MaLoai", "TenLoai", sach.MaLoai);
            return View(sach);
        }
    }
}
