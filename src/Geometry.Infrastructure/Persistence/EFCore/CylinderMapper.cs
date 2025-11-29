using Geometry.Domain.Cylinder;

namespace Geometry.Infrastructure.Persistence.EFCore
{
    /// <summary>
    /// Maps between <see cref="Cylinder"/> domain entities and <see cref="CylinderDBO"/> persistence entities.
    /// </summary>
    public static class CylinderMapper
    {
        /// <summary>
        /// Maps a <see cref="CylinderDBO"/> to a <see cref="Cylinder"/> domain entity.
        /// </summary>
        /// <param name="dbo">The database object to convert.</param>
        /// <returns>The corresponding <see cref="Cylinder"/> domain entity.</returns>
        public static Cylinder ToDomain(CylinderDBO dbo)
        {
            return new Cylinder(dbo.Id, dbo.Radius, dbo.Height);
        }

        /// <summary>
        /// Maps a <see cref="Cylinder"/> domain entity to a <see cref="CylinderDBO"/> persistence entity.
        /// </summary>
        /// <param name="cylinder">The domain entity to convert.</param>
        /// <returns>The corresponding <see cref="CylinderDBO"/>.</returns>
        public static CylinderDBO ToDBO(Cylinder cylinder)
        {
            return new CylinderDBO
            {
                Id = cylinder.Id,
                Radius = cylinder.Radius,
                Height = cylinder.Height
            };
        }
    }
}
