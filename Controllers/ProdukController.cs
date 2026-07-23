using Microsoft.AspNetCore.Mvc;
using SIMTOPIK.Models;
using SIMTOPIK.Services;

namespace SIMTOPIK.Controllers
{
    public class ProdukController : Controller
    {
        private readonly ITokoService _tokoService;
        
        public ProdukController(ITokoService tokoService) 
        { 
            _tokoService = tokoService; 
        }

        // Tampilan Katalog untuk Pelanggan
        public IActionResult Index() 
        {
            return View(_tokoService.GetKatalog());
        }

        // Tampilan Manajemen Stok untuk Admin
        public IActionResult Manajemen() 
        {
            return View(_tokoService.GetKatalog());
        }

        // Action untuk Form Tambah Produk
        public IActionResult Create() 
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Produk produk)
        {
            if (ModelState.IsValid)
            {
                _tokoService.TambahProduk(produk);
                return RedirectToAction("Index");
            }
            return View(produk);
        }

        // --- Fitur Update Stok Baru ---

        // Menampilkan form edit stok
        public IActionResult EditStok(int id) 
        {
            var produk = _tokoService.GetProdukById(id);
            if (produk == null) return NotFound();
            return View(produk);
        }

        // Memproses update stok
        [HttpPost]
        public IActionResult EditStok(int id, int stok)
        {
            _tokoService.UpdateStok(id, stok);
            return RedirectToAction("Manajemen");
        }
    }
}