using Geometry.Domain.CubeModel;

namespace Geometry.Infrastructure.Persistence.EFCore
{
    /// <summary>
    /// Maps between <see cref="Cube"/> domain entities and <see cref="CubeDBO"/> persistence entities.
    /// </summary>
    public static class CubeMapper
    {
        /// <summary>
        /// Maps a <see cref="CubeDBO"/> to a <see cref="Cube"/> domain entity.
        /// </summary>
        /// <param name="dbo">The database object to convert.</param>
        /// <returns>The corresponding <see cref="Cube"/> domain entity.</returns>
        public static Cube ToDomain(CubeDBO dbo)
        {
            // Assumes you have a Cube constructor like:
            // public Cube(Guid id, int sideLength)
            return new Cube(dbo.Id, dbo.SideLength);
        }

        /// <summary>
        /// Maps a <see cref="Cube"/> domain entity to a <see cref="CubeDBO"/> persistence entity.
        /// </summary>
        /// <param name="cube">The domain entity to convert.</param>
        /// <returns>The corresponding <see cref="CubeDBO"/>.</returns>
        public static CubeDBO ToDBO(Cube cube)
        {
            return new CubeDBO
            {
                Id = cube.Id,
                SideLength = cube.SideLength
            };
        }
    }
}
