using MezuniyetOtomasyonu.Models;
using Microsoft.EntityFrameworkCore;

namespace MezuniyetOtomasyonu.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();
    public DbSet<Ogrenci> Ogrenciler => Set<Ogrenci>();
    public DbSet<Oturum> Oturumlar => Set<Oturum>();
    public DbSet<Basvuru> Basvurular => Set<Basvuru>();
    public DbSet<DanismanKarar> DanismanKararlari => Set<DanismanKarar>();
    public DbSet<KomisyonOy> KomisyonOylari => Set<KomisyonOy>();
    public DbSet<MezuniyetListesi> MezuniyetListeleri => Set<MezuniyetListesi>();
    public DbSet<MezuniyetListesiOgrenci> MezuniyetListesiOgrencileri => Set<MezuniyetListesiOgrenci>();
    public DbSet<Mezun> Mezunlar => Set<Mezun>();
    public DbSet<IslemLog> IslemLoglari => Set<IslemLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Enum'lar veritabanında okunabilir string olarak saklanır.
        modelBuilder.Entity<Kullanici>().Property(k => k.Rol).HasConversion<string>().HasMaxLength(30);
        modelBuilder.Entity<Ogrenci>().Property(o => o.CalismaDurumu).HasConversion<string>().HasMaxLength(20);
        modelBuilder.Entity<Oturum>().Property(o => o.Tip).HasConversion<string>().HasMaxLength(20);
        modelBuilder.Entity<Oturum>().Property(o => o.Durum).HasConversion<string>().HasMaxLength(20);
        modelBuilder.Entity<Basvuru>().Property(b => b.Durum).HasConversion<string>().HasMaxLength(30);
        modelBuilder.Entity<DanismanKarar>().Property(d => d.Karar).HasConversion<string>().HasMaxLength(10);
        modelBuilder.Entity<KomisyonOy>().Property(k => k.Karar).HasConversion<string>().HasMaxLength(10);
        modelBuilder.Entity<Mezun>().Property(m => m.CalismaDurumu).HasConversion<string>().HasMaxLength(20);

        modelBuilder.Entity<Ogrenci>().Property(o => o.Gano).HasPrecision(3, 2);
        modelBuilder.Entity<Mezun>().Property(m => m.Gano).HasPrecision(3, 2);

        // Unique index'ler
        modelBuilder.Entity<Kullanici>().HasIndex(k => k.Eposta).IsUnique();
        modelBuilder.Entity<Mezun>().HasIndex(m => m.OgrenciNo).IsUnique();
        modelBuilder.Entity<KomisyonOy>().HasIndex(k => new { k.BasvuruId, k.UyeId }).IsUnique();

        // Bileşik PK
        modelBuilder.Entity<MezuniyetListesiOgrenci>().HasKey(x => new { x.ListeId, x.OgrenciNo });

        // İlişkiler
        modelBuilder.Entity<Ogrenci>()
            .HasOne(o => o.Danisman)
            .WithMany(k => k.DanismanOlduguOgrenciler)
            .HasForeignKey(o => o.DanismanId);

        modelBuilder.Entity<Oturum>()
            .HasOne(o => o.Sonlandiran)
            .WithMany(k => k.SonlandirdigiOturumlar)
            .HasForeignKey(o => o.SonlandiranId);

        modelBuilder.Entity<Basvuru>()
            .HasOne(b => b.Ogrenci)
            .WithMany(o => o.Basvurular)
            .HasForeignKey(b => b.OgrenciNo);

        modelBuilder.Entity<Basvuru>()
            .HasOne(b => b.Oturum)
            .WithMany(o => o.Basvurular)
            .HasForeignKey(b => b.OturumId);

        modelBuilder.Entity<DanismanKarar>()
            .HasOne(d => d.Basvuru)
            .WithMany(b => b.DanismanKararlari)
            .HasForeignKey(d => d.BasvuruId);

        modelBuilder.Entity<DanismanKarar>()
            .HasOne(d => d.Danisman)
            .WithMany(k => k.DanismanKararlari)
            .HasForeignKey(d => d.DanismanId);

        modelBuilder.Entity<KomisyonOy>()
            .HasOne(k => k.Basvuru)
            .WithMany(b => b.KomisyonOylari)
            .HasForeignKey(k => k.BasvuruId);

        modelBuilder.Entity<KomisyonOy>()
            .HasOne(k => k.Uye)
            .WithMany(u => u.KomisyonOylari)
            .HasForeignKey(k => k.UyeId);

        modelBuilder.Entity<MezuniyetListesi>()
            .HasOne(l => l.Oturum)
            .WithMany(o => o.MezuniyetListeleri)
            .HasForeignKey(l => l.OturumId);

        modelBuilder.Entity<MezuniyetListesi>()
            .HasOne(l => l.Olusturan)
            .WithMany(k => k.OlusturduguListeler)
            .HasForeignKey(l => l.OlusturanId);

        modelBuilder.Entity<MezuniyetListesiOgrenci>()
            .HasOne(x => x.Liste)
            .WithMany(l => l.Ogrenciler)
            .HasForeignKey(x => x.ListeId);

        modelBuilder.Entity<MezuniyetListesiOgrenci>()
            .HasOne(x => x.Ogrenci)
            .WithMany(o => o.ListeKayitlari)
            .HasForeignKey(x => x.OgrenciNo);

        modelBuilder.Entity<Mezun>()
            .HasOne(m => m.Ogrenci)
            .WithOne(o => o.Mezun)
            .HasForeignKey<Mezun>(m => m.OgrenciNo);

        modelBuilder.Entity<Mezun>()
            .HasOne(m => m.Oturum)
            .WithMany(o => o.Mezunlar)
            .HasForeignKey(m => m.OturumId);

        modelBuilder.Entity<IslemLog>()
            .HasOne(l => l.Basvuru)
            .WithMany(b => b.IslemLoglari)
            .HasForeignKey(l => l.BasvuruId);

        modelBuilder.Entity<IslemLog>()
            .HasOne(l => l.Kullanici)
            .WithMany(k => k.IslemLoglari)
            .HasForeignKey(l => l.KullaniciId);

        // Cascade delete kapalı: döngüsel/çoklu cascade yolu hatalarını önlemek için tüm FK'ler Restrict.
        foreach (var fk in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
        {
            fk.DeleteBehavior = DeleteBehavior.Restrict;
        }

        SeedData.Seed(modelBuilder);
    }
}
