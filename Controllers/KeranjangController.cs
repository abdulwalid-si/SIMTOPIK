using Microsoft.AspNetCore.Mvc;

namespace SIMTOPIK.Controllers
{
    public class KeranjangController : Controller
    {
        public IActionResult Index() 
        {
            return View();
        }

        [HttpPost]
        public IActionResult Tambah(int id)
        {
            // Di sini kita bisa menambahkan logika penyimpanan ke Session atau Keranjang DB
            // Untuk sementara, kita berikan notifikasi sukses menggunakan TempData
            TempData["SuccessMessage"] = "Produk dengan ID " + id + " berhasil ditambahkan ke keranjang!";
            
            return RedirectToAction("Index", "Produk");
        }
    }
}