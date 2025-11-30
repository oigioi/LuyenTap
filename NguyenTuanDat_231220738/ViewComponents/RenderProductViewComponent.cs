using Microsoft.AspNetCore.Mvc;
using NguyenTuanDat_231220738.Models;

namespace NguyenTuanDat_231220738.ViewComponents
{
    public class RenderProductViewComponent : ViewComponent
    {
        private readonly QlsachContext _context;

        public RenderProductViewComponent(QlsachContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            List<Sach> sachs = _context.Saches.Where(s => s.GiaBan>=100).ToList();
            return View(sachs);
        }
    }
}
