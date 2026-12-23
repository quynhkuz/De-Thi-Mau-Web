using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TK_WEB.Models;

namespace TK_WEB.Controllers;

public class HomeController : Controller
{

    private readonly QLHangHoaContext _db;

    public HomeController(QLHangHoaContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        var hangHoas = _db.HangHoas.Where(h => h.Gia >= 100).ToList();
        return View(hangHoas);
    }

    // public IActionResult Index()
    // {
    //     return View();
    // }



    public IActionResult LocTheoLoai(int maLoai)
    {
        var hangHoas = _db.HangHoas.Where(h => h.MaLoai == maLoai).ToList();
        return PartialView("Q_V5250485_Main2", hangHoas);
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
