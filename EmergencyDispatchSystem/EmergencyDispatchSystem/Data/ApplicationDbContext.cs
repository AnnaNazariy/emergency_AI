using EmergencyDispatchSystem.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EmergencyDispatchSystem.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Incident> Incidents => Set<Incident>();
    public DbSet<EmergencyUnit> EmergencyUnits => Set<EmergencyUnit>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Crew> Crews => Set<Crew>();
    public DbSet<CrewMember> CrewMembers => Set<CrewMember>();
    public DbSet<DispatchAssignment> DispatchAssignments => Set<DispatchAssignment>();
    public DbSet<ResponseRule> ResponseRules => Set<ResponseRule>();
    public DbSet<VehicleTelemetry> VehicleTelemetries => Set<VehicleTelemetry>();
    public DbSet<SystemSettings> SystemSettings => Set<SystemSettings>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<EmergencyUnit>()
            .HasMany(x => x.Vehicles)
            .WithOne(x => x.EmergencyUnit)
            .HasForeignKey(x => x.EmergencyUnitId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<EmergencyUnit>()
            .HasMany(x => x.Crews)
            .WithOne(x => x.EmergencyUnit)
            .HasForeignKey(x => x.EmergencyUnitId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Crew>()
            .HasMany(x => x.CrewMembers)
            .WithOne(x => x.Crew)
            .HasForeignKey(x => x.CrewId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Vehicle>()
            .HasMany(x => x.Telemetries)
            .WithOne(x => x.Vehicle)
            .HasForeignKey(x => x.VehicleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Incident>()
            .HasMany(x => x.DispatchAssignments)
            .WithOne(x => x.Incident)
            .HasForeignKey(x => x.IncidentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<DispatchAssignment>()
            .HasOne(x => x.Vehicle)
            .WithMany(x => x.DispatchAssignments)
            .HasForeignKey(x => x.VehicleId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<DispatchAssignment>()
            .HasOne(x => x.Crew)
            .WithMany(x => x.DispatchAssignments)
            .HasForeignKey(x => x.CrewId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Entity<DispatchAssignment>()
            .HasOne(x => x.EmergencyUnit)
            .WithMany()
            .HasForeignKey(x => x.EmergencyUnitId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}