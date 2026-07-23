using Microsoft.EntityFrameworkCore;
using SIMTOPIK.Models; // Pastikan Model ada di sini

namespace SIMTOPIK.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Produk> Produks { get; set; }
    }
}