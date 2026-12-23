
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TK_WEB.Models;

namespace TK_WEB.Controllers
{
    public class HangHoaController : Controller
    {

        private readonly QLHangHoaContext _db;

        public HangHoaController(QLHangHoaContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View("Error!");
        }




        //câu 5
        // Mở form trống
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.DsLoai = new SelectList(_db.LoaiHangs.ToList(), "MaLoai", "TenLoai");
            return View();
        }

        // Bấm nút Create thì vào đây
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("MaLoai,TenHang,Gia,Anh")] HangHoa hh)
        {
            ModelState.Remove("MaLoaiNavigation");

            if (ModelState.IsValid)
            {
                _db.HangHoas.Add(hh);
                _db.SaveChanges();
                return RedirectToAction("Index", "Home");
            }

            // Có lỗi: nạp lại danh sách loại rồi hiện lại form
            ViewBag.DsLoai = new SelectList(_db.LoaiHangs.ToList(), "MaLoai", "TenLoai");
            return View(hh);
        }



    }
}
