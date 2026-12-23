using EduHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Persistence;

public class EduHubDbContext(DbContextOptions<EduHubDbContext> options) : DbContext(options)
{
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Club> Clubs => Set<Club>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Registration> Registrations => Set<Registration>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Member>(b =>
        {
            b.ToTable("members");
            b.HasKey(m => m.Id);
            b.Property(m => m.StudentId).HasMaxLength(20).IsRequired();
            b.HasIndex(m => m.StudentId).IsUnique();
            b.Property(m => m.FullName).HasMaxLength(150).IsRequired();
            b.Property(m => m.Email).HasMaxLength(200).IsRequired();
            b.HasIndex(m => m.Email).IsUnique();
        });

        modelBuilder.Entity<Club>(b =>
        {
            b.ToTable("clubs");
            b.HasKey(c => c.Id);
            b.Property(c => c.Name).HasMaxLength(150).IsRequired();
            b.Property(c => c.Description).HasMaxLength(1000);
        });

        modelBuilder.Entity<Event>(b =>
        {
            b.ToTable("events");
            b.HasKey(e => e.Id);
            b.Property(e => e.Name).HasMaxLength(200).IsRequired();
            b.Property(e => e.Description).HasMaxLength(2000);
            b.Property(e => e.Location).HasMaxLength(200);
            b.Property(e => e.Capacity).HasDefaultValue(100);
            b.HasOne<Club>()
                .WithMany()
                .HasForeignKey(e => e.ClubId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Registration>(b =>
        {
            b.ToTable("registrations");
            b.HasKey(r => r.Id);
            b.Property(r => r.Status).HasMaxLength(20).IsRequired();
            b.HasOne<Member>()
                .WithMany()
                .HasForeignKey(r => r.MemberId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne<Event>()
                .WithMany()
                .HasForeignKey(r => r.EventId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasIndex(r => new { r.MemberId, r.EventId }).IsUnique();
        });
    }

    public async Task SeedAsync(CancellationToken ct = default)
    {
        if (await Clubs.AnyAsync(ct))
            return;

        var techClub = Club.Create("CLB Công nghệ", "Chia sẻ kiến thức lập trình, AI và phát triển phần mềm.");
        var musicClub = Club.Create("CLB Âm nhạc", "Giao lưu biểu diễn nhạc cụ và thanh nhạc sinh viên.");
        var photoClub = Club.Create("CLB Nhiếp ảnh", "Thực hành chụp ảnh, hậu kỳ và tổ chức triển lãm.");

        var ev1 = Event.Create(
            "Workshop EF Core & PostgreSQL",
            techClub.Id,
            DateTime.UtcNow.AddDays(7),
            capacity: 2,
            description: "Buổi thực hành nhỏ để demo trạng thái sự kiện đầy.",
            location: "Phòng Lab A201");

        var ev2 = Event.Create(
            "Đêm nhạc Acoustic cuối kỳ",
            musicClub.Id,
            DateTime.UtcNow.AddDays(14),
            capacity: 50,
            description: "Giao lưu âm nhạc dành cho toàn bộ sinh viên.",
            location: "Hội trường B1");

        var m1 = Member.Create("SV001", "Nguyễn Văn An", "an.nguyen@eduhub.edu.vn");
        var m2 = Member.Create("SV002", "Trần Thị Bình", "binh.tran@eduhub.edu.vn");
        var m3 = Member.Create("SV003", "Lê Hoàng Cường", "cuong.le@eduhub.edu.vn");

        Clubs.AddRange(techClub, musicClub, photoClub);
        Events.AddRange(ev1, ev2);
        Members.AddRange(m1, m2, m3);
        await SaveChangesAsync(ct);
    }
}
