using Microsoft.EntityFrameworkCore;

namespace QuanLyDonHangShopOnline;

public class AppDbContext : DbContext
{
    // >>> ĐỔI "Server=." CHO ĐÚNG MÁY CỦA BẠN <<<
    // Ví dụ: Server=.\SQLEXPRESS  |  Server=(localdb)\MSSQLLocalDB  |  Server=localhost
    public const string ConnectionString =
        "Server=localhost\\SQLEXPRESS;Database=QuanLyDonHangShopOnline;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=5;";

    public DbSet<SanPham> SanPhams => Set<SanPham>();
    public DbSet<DonHang> DonHangs => Set<DonHang>();
    public DbSet<ChiTietDon> ChiTietDons => Set<ChiTietDon>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlServer(ConnectionString);

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<SanPham>(e =>
        {
            e.ToTable("SanPham");
            e.HasKey(x => x.MaSP);
            e.Property(x => x.TenSP).HasMaxLength(200);
            e.Property(x => x.DanhMuc).HasMaxLength(100);
            e.Property(x => x.DonGia).HasColumnType("decimal(18,0)");
        });

        mb.Entity<DonHang>(e =>
        {
            e.ToTable("DonHang");
            e.HasKey(x => x.MaDon);
            e.Property(x => x.NgayDat).HasColumnType("datetime2(0)");
            e.Property(x => x.TenKhach).HasMaxLength(100);
            e.Property(x => x.SDT).HasMaxLength(15).IsUnicode(false);
            e.Property(x => x.DiaChi).HasMaxLength(250);
            e.Property(x => x.TrangThai).HasMaxLength(30);
            e.Ignore(x => x.TongTien);
        });

        mb.Entity<ChiTietDon>(e =>
        {
            e.ToTable("ChiTietDon");
            e.HasKey(x => new { x.MaDon, x.MaSP });
            e.Property(x => x.TenSP).HasMaxLength(200);
            e.Property(x => x.DonGia).HasColumnType("decimal(18,0)");
            e.Ignore(x => x.ThanhTien);

            e.HasOne(x => x.DonHang).WithMany(d => d.ChiTiet)
             .HasForeignKey(x => x.MaDon).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.SanPham).WithMany()
             .HasForeignKey(x => x.MaSP).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
