using Microsoft.EntityFrameworkCore;
using WarrantRiskMonitor.API.Models;

namespace WarrantRiskMonitor.API.Data
{
    public class WarrantDbContext : DbContext
    {
        public WarrantDbContext(
            DbContextOptions<WarrantDbContext> options)
            : base(options)
        {
        }

        // 權證基本資料
        public DbSet<WarrantMaster> Warrant_Master
            => Set<WarrantMaster>();

        // 試算歷史紀錄
        public DbSet<WarrantTrialLog> Warrant_Trial_Log
            => Set<WarrantTrialLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =========================
            // Warrant_Master
            // =========================
            modelBuilder.Entity<WarrantMaster>(entity =>
            {
                entity.ToTable("Warrant_Master", table =>
                {
                    table.HasCheckConstraint(
                        "CK_Warrant_Master_Strike_Price",
                        "[Strike_Price] > 0");

                    table.HasCheckConstraint(
                        "CK_Warrant_Master_Conversion_Ratio",
                        "[Conversion_Ratio] > 0");

                    table.HasCheckConstraint(
                        "CK_Warrant_Master_Position_Qty",
                        "[Position_Qty] >= 0");

                    table.HasCheckConstraint(
                        "CK_Warrant_Master_Warrant_Type",
                        "[Warrant_Type] IN ('CALL', 'PUT')");
                });

                entity.HasKey(x => x.Warrant_ID);

                entity.Property(x => x.Warrant_ID)
                    .HasColumnType("varchar(10)")
                    .IsRequired();

                entity.Property(x => x.Strike_Price)
                    .HasPrecision(18, 4);

                entity.Property(x => x.Conversion_Ratio)
                    .HasPrecision(18, 4);

                entity.Property(x => x.Warrant_Type)
                    .HasColumnType("varchar(4)")
                    .IsRequired();

                entity.Property(x => x.Position_Qty)
                    .IsRequired();
            });

            // =========================
            // Warrant_Trial_Log
            // =========================
            modelBuilder.Entity<WarrantTrialLog>(entity =>
            {
                entity.ToTable("Warrant_Trial_Log", table =>
                {
                    table.HasCheckConstraint(
                        "CK_Warrant_Trial_Log_Market_Price",
                        "[Market_Price] > 0");

                    table.HasCheckConstraint(
                        "CK_Warrant_Trial_Log_Theory_Price",
                        "[Theory_Price] >= 0");

                    table.HasCheckConstraint(
                        "CK_Warrant_Trial_Log_Hedge_Qty",
                        "[Hedge_Qty] >= 0");
                });

                entity.HasKey(x => x.Log_ID);

                entity.Property(x => x.Log_ID)
                    .UseIdentityColumn();

                entity.Property(x => x.Warrant_ID)
                    .HasColumnType("varchar(10)")
                    .IsRequired();

                entity.Property(x => x.Market_Price)
                    .HasPrecision(18, 4);

                entity.Property(x => x.Theory_Price)
                    .HasPrecision(18, 4);

                entity.Property(x => x.Hedge_Qty)
                    .HasPrecision(18, 2);

                entity.Property(x => x.Created_Time)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("GETDATE()");

                // 設定外鍵
                entity.HasOne<WarrantMaster>()
                    .WithMany()
                    .HasForeignKey(x => x.Warrant_ID)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}