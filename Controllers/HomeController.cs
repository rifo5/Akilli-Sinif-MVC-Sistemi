using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AkilliSinifWebApp.Models;

using Microsoft.EntityFrameworkCore;

namespace AkilliSinifWebApp.Controllers;

public class HomeController : Controller
{
    private readonly AkilliSinifDbContext _context;

    public HomeController(AkilliSinifDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string sortOrder = "tarih")
    {
        ViewData["CurrentSort"] = sortOrder;

        var raporQuery = _context.VwSinifOlcumRaporus.AsQueryable();

        raporQuery = sortOrder switch
        {
            "co2" => raporQuery.OrderByDescending(r => r.Co2Degeri),
            "sicaklik" => raporQuery.OrderByDescending(r => r.Sicaklik),
            "nem" => raporQuery.OrderByDescending(r => r.Nem),
            "isik" => raporQuery.OrderByDescending(r => r.IsikOrani),
            _ => raporQuery.OrderByDescending(r => r.KayitZamani),
        };

        var raporVerileri = await raporQuery.ToListAsync();
        return View(raporVerileri);
    }

    [HttpGet]
    public IActionResult Ekle()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Ekle(int SensorID, decimal Sicaklik, int CO2_Degeri, decimal? Nem, int? IsikOrani, bool DolulukDurumu)
    {
        // Parameter check & Stored Procedure execution
        await _context.Database.ExecuteSqlRawAsync(
            "EXEC Sp_YeniOlcumEkle @SensorID={0}, @Sicaklik={1}, @CO2_Degeri={2}, @Nem={3}, @IsikOrani={4}, @DolulukDurumu={5}",
            SensorID, Sicaklik, CO2_Degeri, Nem, IsikOrani, DolulukDurumu);

        return RedirectToAction("Index");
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
