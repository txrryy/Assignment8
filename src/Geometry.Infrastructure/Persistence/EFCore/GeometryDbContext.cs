using System;
using Microsoft.EntityFrameworkCore;

namespace Geometry.Infrastructure.Persistence.EFCore
{
    /// <summary>
    /// Entity Framework Core database context for the Geometry application.
    /// Manages database connections and entity configurations.
    /// </summary>
    public class GeometryDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GeometryDbContext"/> class.
        /// </summary>
        /// <param name="options">The options to be used by the DbContext.</param>
        public GeometryDbContext(DbContextOptions<GeometryDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// Gets or sets the DbSet for cube entities.
        /// </summary>
        public DbSet<CubeDBO> Cubes { get; set; } = null!;

        /// <summary>
        /// Gets or sets the DbSet for cylinder entities.
        /// </summary>
        public DbSet<CylinderDBO> Cylinders { get; set; } = null!;

        /// <summary>
        /// Configures the schema needed for the geometry database.
        /// </summary>
        /// <param name="modelBuilder">The builder being used to construct the model for this context.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Cube entity
            modelBuilder.Entity<CubeDBO>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.SideLength)
                    .IsRequired();
            });

            // Configure Cylinder entity
            modelBuilder.Entity<CylinderDBO>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Radius)
                    .IsRequired();
                entity.Property(e => e.Height)
                    .IsRequired();
            });
        }
    }

    /// <summary>
    /// Database representation of a cube entity.
    /// </summary>
    public class CubeDBO
    {
        /// <summary>
        /// Gets or sets the identifier of the cube.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the length of one side of the cube.
        /// </summary>
        public int SideLength { get; set; }
    }
}
