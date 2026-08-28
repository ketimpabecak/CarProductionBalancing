using BalancingApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace BalancingApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Planning> Plannings => Set<Planning>();
    public DbSet<PlanningSlot> PlanningSlots => Set<PlanningSlot>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Planning>()
            .HasIndex(p => p.RequestCode)
            .IsUnique();

        modelBuilder.Entity<PlanningSlot>()
            .HasOne(ps => ps.Planning)
            .WithMany(p => p.Slots)
            .HasForeignKey(ps => ps.PlanningId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}