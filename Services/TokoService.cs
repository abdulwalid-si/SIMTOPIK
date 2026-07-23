using SIMTOPIK.Data;
using SIMTOPIK.Models;
using SIMTOPIK.Resources.ViewModels;

namespace SIMTOPIK.Services
{
    public class TokoService : ITokoService
    {
        private readonly AppDbContext _context;
        
        public TokoService(AppDbContext context) 
        { 
            _context = context; 
        }

        public List<ProdukViewModel> GetKatalog()
        {
            return _context.Produks.Select(p => new ProdukViewModel
            {
                Id = p.Id,
                Nama = p.NamaProduk,
                Harga = p.Harga,
                Stok = p.Stok
            }).ToList();
        }

        public void TambahProduk(Produk produk)
        {
            _context.Produks.Add(produk);
            _context.SaveChanges();
        }

        // Mengambil data produk berdasarkan ID untuk proses edit
        public Produk GetProdukById(int id)
        {
            return _context.Produks.Find(id);
        }

        // Menyimpan perubahan stok ke database
        public void UpdateStok(int id, int stokBaru)
        {
            var produk = _context.Produks.Find(id);
            if (produk != null)
            {
                produk.Stok = stokBaru;
                _context.SaveChanges();
            }
        }
    }
}