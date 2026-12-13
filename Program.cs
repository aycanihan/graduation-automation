using System.Text.Encodings.Web;
using System.Text.Unicode;
using MezuniyetOtomasyonu.Data;
using MezuniyetOtomasyonu.Models;
using Microsoft.AspNetCore.Identity;
using MezuniyetOtomasyonu.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.WebEncoders;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Türkçe karakterler (ş, ğ, ı, ö...) HTML çıktısında &#x15F; gibi kodlanmadan yazılsın.
builder.Services.Configure<WebEncoderOptions>(options =>
    options.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Personel şifreleri ASP.NET Core'un dahili PasswordHasher'ı ile doğrulanır (ek paket yok).
builder.Services.AddScoped<IPasswordHasher<Kullanici>, PasswordHasher<Kullanici>>();
builder.Services.AddScoped<IPasswordHasher<Ogrenci>, PasswordHasher<Ogrenci>>();

// Üniversite web servisleri: şimdilik mock. Gerçek servis gelince yalnızca bu iki satır değişecek.
builder.Services.AddScoped<IOgrenciBilgiServisi, MockOgrenciBilgiServisi>();
builder.Services.AddScoped<IMezuniyetUygunlukServisi, MockMezuniyetUygunlukServisi>();

// Liste oluşturma / oturum planlama ortak iş kuralları (controller ve arka plan görevi kullanır).
builder.Services.AddScoped<MezuniyetService>();

// Boş veritabanına (ör. ilk deploy) bir kez demo veri ekler.
builder.Services.AddScoped<DemoVeriInitializer>();

// Oturumları ve tarihi gelen listeleri otomatik yöneten arka plan görevi (açılışta + 6 saatte bir).
builder.Services.AddHostedService<OturumOtomasyonuService>();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Açılışta: önce migration'lar, sonra (yalnızca veritabanı boşsa) demo veri.
// app.Run() öncesinde çalıştığı için hosted service'ler (otomatik oturum görevi) henüz başlamamıştır; çakışma olmaz.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();

    try
    {
        await scope.ServiceProvider.GetRequiredService<DemoVeriInitializer>().YukleAsync();
    }
    catch (Exception ex)
    {
        // Demo veri yüklenemese de uygulama açılır (transaction geri alınmıştır, yarım veri kalmaz).
        app.Logger.LogError(ex, "Demo veri yüklenemedi.");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Giris}/{id?}")
    .WithStaticAssets();


app.Run();
