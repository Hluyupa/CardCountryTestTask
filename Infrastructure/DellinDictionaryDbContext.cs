using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class DellinDictionaryDbContext : DbContext
{
    public DellinDictionaryDbContext(DbContextOptions<DellinDictionaryDbContext>  options) : base(options)
    {
        
    }
    
    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Office>(entity =>
        {
            entity.HasKey(o => o.Id);
            entity.Property(o => o.Id).ValueGeneratedOnAdd();
            
            entity.OwnsOne(o => o.Coordinates, coords =>
            {
                coords.Property(c => c.Latitude).HasColumnName(nameof(Coordinates.Latitude));
                coords.Property(c => c.Longitude).HasColumnName(nameof(Coordinates.Longitude));
            });
        });

        builder.Entity<Phone>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Id).ValueGeneratedOnAdd();
        });
        
        builder.Entity<Office>()
            .HasMany(o => o.Phones)
            .WithOne(p => p.Office)
            .HasForeignKey(p => p.OfficeId)
            .IsRequired();
    }
    
    public DbSet<Office> Offices { get; set; }
    
    public DbSet<Phone> Phones { get; set; }
}