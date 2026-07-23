namespace SIMTOPIK.Resources.ViewModels
{
    public class ProdukViewModel
    {
        public int Id { get; set; }
        public string Nama { get; set; } = string.Empty;
        public decimal Harga { get; set; }
        public string HargaFormatted => Harga.ToString("C0", new System.Globalization.CultureInfo("id-ID"));
        public int Stok { get; set; }
    }
}