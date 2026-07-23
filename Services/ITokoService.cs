using SIMTOPIK.Resources.ViewModels;
using SIMTOPIK.Models;

namespace SIMTOPIK.Services
{
    public interface ITokoService
    {
        // Mendapatkan semua produk untuk katalog
        List<ProdukViewModel> GetKatalog();

        // Menambah produk baru ke database
        void TambahProduk(Produk produk);

        // Mendapatkan satu produk berdasarkan ID (digunakan untuk edit)
        Produk GetProdukById(int id);

        // Memperbarui jumlah stok produk
        void UpdateStok(int id, int stokBaru);
    }
}