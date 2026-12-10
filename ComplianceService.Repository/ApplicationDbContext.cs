using ComplianceService.Domain.Identity;
using ComplianceService.Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ComplianceService.Repository;

public class ApplicationDbContext 
    : IdentityDbContext<ColdChainApplicationUser, IdentityRole<Guid>, Guid>{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    public virtual DbSet<Batch> Batches { get; set; }
    public virtual DbSet<Item> Items { get; set; }
    public virtual DbSet<SensorReading> SensorReadings { get; set; }
    public virtual DbSet<Shipment> Shipments { get; set; }
    public virtual DbSet<Violation> Violations { get; set; }
}