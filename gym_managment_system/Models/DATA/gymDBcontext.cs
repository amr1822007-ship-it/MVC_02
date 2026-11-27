using gym_managment_system.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
namespace gym_managment_system.Models.DATA;

public class gymDbContext : DbContext
{
    public gymDbContext(DbContextOptions<gymDbContext> options) : base(options) {}
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<Plan> Plans => Set<Plan>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<MemberPlan> MemberPlans => Set<MemberPlan>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigureMember(modelBuilder);
        ConfigureTrainer(modelBuilder);
        ConfigurePlan(modelBuilder);
        ConfigureSession(modelBuilder);
        ConfigureMemberPlan(modelBuilder);
    }
    private static void ConfigureMember(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Member>(entity =>
        {
            entity.HasKey(m => m.Id);

            entity.Property(m => m.Name)
                .HasColumnType("varchar(50)")
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(m => m.Email)
                .HasColumnType("varchar(100)")
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(m => m.Email).IsUnique();

            entity.Property(m => m.Phone)
                .HasColumnType("varchar(11)")
                .HasMaxLength(11)
                .IsRequired();

            entity.HasIndex(m => m.Phone).IsUnique();

            entity.Property(m => m.DateOfBirth).IsRequired();
            entity.Property(m => m.Gender).IsRequired();

            entity.Property(m => m.JoinDate)
                .HasDefaultValueSql("GETDATE()")
                .IsRequired();

            entity.Property(m => m.Photo)
                .HasMaxLength(255);

            entity.OwnsOne(m => m.Address, address =>
            {
                address.Property(a => a.BuildingNumber)
                    .HasColumnName("BuildingNumber")
                    .IsRequired();

                address.Property(a => a.Street)
                    .HasColumnName("Street")
                    .HasMaxLength(100)
                    .IsRequired();

                address.Property(a => a.City)
                    .HasColumnName("City")
                    .HasMaxLength(50)
                    .IsRequired();
            });
        });
    }
    private static void ConfigureTrainer(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Trainer>(entity =>
        {
            entity.HasKey(t => t.Id);

            entity.Property(t => t.Name)
                .HasColumnType("varchar(50)")
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(t => t.Email)
                .HasColumnType("varchar(100)")
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(t => t.Email).IsUnique();

            entity.Property(t => t.Phone)
                .HasColumnType("varchar(11)")
                .HasMaxLength(11)
                .IsRequired();

            entity.HasIndex(t => t.Phone).IsUnique();

            entity.Property(t => t.DateOfBirth).IsRequired();
            entity.Property(t => t.Gender).IsRequired();

            entity.Property(t => t.HireDate)
                .HasDefaultValueSql("GETDATE()")
                .IsRequired();

            entity.Property(t => t.Speciality)
                .HasMaxLength(100)
                .IsRequired();

            entity.OwnsOne(t => t.Address, address =>
            {
                address.Property(a => a.BuildingNumber)
                    .HasColumnName("BuildingNumber")
                    .IsRequired();

                address.Property(a => a.Street)
                    .HasColumnName("Street")
                    .HasMaxLength(100)
                    .IsRequired();

                address.Property(a => a.City)
                    .HasColumnName("City")
                    .HasMaxLength(50)
                    .IsRequired();
            });
        });
    }
    private static void ConfigurePlan(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Plan>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Name)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(p => p.Description)
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(p => p.DurationDays).IsRequired();

            entity.Property(p => p.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            entity.Property(p => p.IsActive)
                .HasDefaultValue(true)
                .IsRequired();

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Plan_DurationDays", "[DurationDays] >= 1 AND [DurationDays] <= 365");
                t.HasCheckConstraint("CK_Plan_Price", "[Price] >= 0");
            });
        });
    }
    private static void ConfigureSession(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Session>(entity =>
        {
            entity.HasKey(s => s.Id);

            entity.Property(s => s.Description)
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(s => s.Capacity).IsRequired();
            entity.Property(s => s.StartDate).IsRequired();
            entity.Property(s => s.EndDate).IsRequired();

            entity.HasOne(s => s.Trainer)
                .WithMany(t => t.Sessions)
                .HasForeignKey(s => s.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Session_Capacity", "[Capacity] >= 1 AND [Capacity] <= 25");
                t.HasCheckConstraint("CK_Session_DateRange", "[EndDate] > [StartDate]");
            });
        });
    }
    private static void ConfigureMemberPlan(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MemberPlan>(entity =>
        {
            entity.HasKey(mp => mp.Id);

            entity.Property(mp => mp.StartDate)
                .HasDefaultValueSql("GETDATE()")
                .IsRequired();

            entity.Property(mp => mp.EndDate).IsRequired();
            entity.Property(mp => mp.IsCancelled).HasDefaultValue(false);

            entity.Ignore(mp => mp.Status);

            entity.HasOne(mp => mp.Member)
                .WithMany(m => m.MemberPlans)
                .HasForeignKey(mp => mp.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(mp => mp.Plan)
                .WithMany(p => p.MemberPlans)
                .HasForeignKey(mp => mp.PlanId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_MemberPlan_DateRange", "[EndDate] > [StartDate]");
            });
        });
    }
}