using Microsoft.AspNetCore.Mvc;
using NguyenTuanDat_231220738.Models;

namespace NguyenTuanDat_231220738.ViewComponents
{
    public class RenderNavViewComponent : ViewComponent
    {
        private readonly QlsachContext _context;

        public RenderNavViewComponent(QlsachContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            List<LoaiSach> loaiSaches = _context.LoaiSaches.ToList();
            return View(loaiSaches);
        }
    }
}
