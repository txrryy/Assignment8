using System;
using System.Threading.Tasks;
using Geometry.Domain.Cylinder;
using Microsoft.EntityFrameworkCore;

namespace Geometry.Infrastructure.Persistence.EFCore
{
    /// <summary>
    /// Entity Framework Core implementation of the <see cref="ICylinderRepository"/> interface.
    /// Provides persistence operations for <see cref="Cylinder"/> entities using EF Core.
    /// </summary>
    public class CylinderRepository : ICylinderRepository
    {
        private readonly GeometryDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="CylinderRepository"/> class.
        /// </summary>
        /// <param name="context">The database context to use for persistence operations.</param>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="context"/> is null.</exception>
        public CylinderRepository(GeometryDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <inheritdoc />
        public async Task<Cylinder?> GetAsync(Guid id)
        {
            var dbo = await _context.Cylinders
                .FirstOrDefaultAsync(c => c.Id == id);

            return dbo == null ? null : CylinderMapper.ToDomain(dbo);
        }

        /// <inheritdoc />
        public async Task CreateAsync(Cylinder cylinder)
        {
            if (cylinder == null)
            {
                throw new ArgumentNullException(nameof(cylinder));
            }

            var dbo = CylinderMapper.ToDBO(cylinder);
            await _context.Cylinders.AddAsync(dbo);
            await _context.SaveChangesAsync();
        }

        /// <inheritdoc />
        public async Task UpdateAsync(Cylinder cylinder)
        {
            if (cylinder == null)
            {
                throw new ArgumentNullException(nameof(cylinder));
            }

            var existing = await _context.Cylinders
                .FirstOrDefaultAsync(c => c.Id == cylinder.Id);

            if (existing == null)
            {
                var dbo = CylinderMapper.ToDBO(cylinder);
                await _context.Cylinders.AddAsync(dbo);
            }
            else
            {
                existing.Radius = cylinder.Radius;
                existing.Height = cylinder.Height;
                _context.Cylinders.Update(existing);
            }

            await _context.SaveChangesAsync();
        }

        /// <inheritdoc />
        public async Task DeleteAsync(Guid id)
        {
            var existing = await _context.Cylinders
                .FirstOrDefaultAsync(c => c.Id == id);

            if (existing == null)
            {
                return; // nothing to delete
            }

            _context.Cylinders.Remove(existing);
            await _context.SaveChangesAsync();
        }
    }
}
