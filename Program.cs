using Microsoft.EntityFrameworkCore;
using SIMTOPIK.Data;
using SIMTOPIK.Services;
using SIMTOPIK.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Tambahkan DbContext (InMemory Database)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("DbToko"));

// 2. Daftarkan Service
builder.Services.AddScoped<ITokoService, TokoService>();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// 3. Inisialisasi Data Awal (Seed Data)
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!context.Produks.Any())
    {
        context.Produks.AddRange(
            new Produk { NamaProduk = "Keripik Singkong Balado", Harga = 15000, Stok = 50 },
            new Produk { NamaProduk = "Keripik Pisang Coklat", Harga = 18000, Stok = 30 },
            new Produk { NamaProduk = "Keripik Tempe Gurih", Harga = 12000, Stok = 40 }
        );
        context.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();