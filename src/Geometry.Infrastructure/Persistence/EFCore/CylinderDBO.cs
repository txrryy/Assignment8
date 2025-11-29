using System;

namespace Geometry.Infrastructure.Persistence.EFCore
{
    /// <summary>
    /// Database representation of a cylinder entity.
    /// </summary>
    public class CylinderDBO
    {
        /// <summary>
        /// Gets or sets the identifier of the cylinder.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Gets or sets the radius of the cylinder.
        /// </summary>
        public double Radius { get; set; }

        /// <summary>
        /// Gets or sets the height of the cylinder.
        /// </summary>
        public double Height { get; set; }
    }
}
