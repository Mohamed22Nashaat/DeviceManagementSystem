using Microsoft.EntityFrameworkCore;
using DeviceManagementSystem.Models;

namespace DeviceManagementSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<PropertyItem> PropertyItems { get; set; }
        public DbSet<CategoryProperty> CategoryProperties { get; set; }
        public DbSet<Device> Devices { get; set; }
        public DbSet<DevicePropertyValue> DevicePropertyValues { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure composite keys
            modelBuilder.Entity<CategoryProperty>()
                .HasKey(cp => new { cp.CategoryId, cp.PropertyItemId });

            modelBuilder.Entity<DevicePropertyValue>()
                .HasKey(dpv => new { dpv.DeviceId, dpv.PropertyItemId });

            // Configure relationships
            modelBuilder.Entity<CategoryProperty>()
                .HasOne(cp => cp.Category)
                .WithMany(c => c.CategoryProperties)
                .HasForeignKey(cp => cp.CategoryId);

            modelBuilder.Entity<CategoryProperty>()
                .HasOne(cp => cp.PropertyItem)
                .WithMany(pi => pi.CategoryProperties)
                .HasForeignKey(cp => cp.PropertyItemId);

            modelBuilder.Entity<DevicePropertyValue>()
                .HasOne(dpv => dpv.Device)
                .WithMany(d => d.PropertyValues)
                .HasForeignKey(dpv => dpv.DeviceId);

            modelBuilder.Entity<DevicePropertyValue>()
                .HasOne(dpv => dpv.PropertyItem)
                .WithMany(pi => pi.DevicePropertyValues)
                .HasForeignKey(dpv => dpv.PropertyItemId);
        }
    }
}