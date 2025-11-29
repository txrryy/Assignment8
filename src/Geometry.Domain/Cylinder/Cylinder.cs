using System;

namespace Geometry.Domain.Cylinder
{
    /// <summary>
    /// Represents a 3D cylinder with a radius and height.
    /// </summary>
    public class Cylinder
    {
        /// <summary>
        /// The unique identifier of the cylinder.
        /// </summary>
        public Guid Id { get; private set; }

        /// <summary>
        /// The radius of the cylinder.
        /// </summary>
        public double Radius { get; private set; }

        /// <summary>
        /// The height of the cylinder.
        /// </summary>
        public double Height { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Cylinder"/> class
        /// with a new identifier.
        /// </summary>
        /// <param name="radius">The radius of the cylinder. Must be greater than zero.</param>
        /// <param name="height">The height of the cylinder. Must be greater than zero.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when <paramref name="radius"/> or <paramref name="height"/> 
        /// are less than or equal to zero.
        /// </exception>
        public Cylinder(double radius, double height)
            : this(Guid.NewGuid(), radius, height)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Cylinder"/> class
        /// with an existing identifier. Intended for rehydration from persistence.
        /// </summary>
        /// <param name="id">The unique identifier of the cylinder.</param>
        /// <param name="radius">The radius of the cylinder. Must be greater than zero.</param>
        /// <param name="height">The height of the cylinder. Must be greater than zero.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when <paramref name="radius"/> or <paramref name="height"/> 
        /// are less than or equal to zero.
        /// </exception>
        public Cylinder(Guid id, double radius, double height)
        {
            if (radius <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(radius), "Radius must be greater than zero.");
            }

            if (height <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(height), "Height must be greater than zero.");
            }

            Id = id;
            Radius = radius;
            Height = height;
        }

        /// <summary>
        /// Updates the dimensions of the cylinder.
        /// </summary>
        /// <param name="radius">The new radius. Must be greater than zero.</param>
        /// <param name="height">The new height. Must be greater than zero.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when <paramref name="radius"/> or <paramref name="height"/> 
        /// are less than or equal to zero.
        /// </exception>
        public void UpdateDimensions(double radius, double height)
        {
            if (radius <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(radius), "Radius must be greater than zero.");
            }

            if (height <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(height), "Height must be greater than zero.");
            }

            Radius = radius;
            Height = height;
        }

        /// <summary>
        /// Calculates the volume of the cylinder.
        /// </summary>
        /// <returns>The volume of the cylinder.</returns>
        public double GetVolume()
        {
            return Math.PI * Radius * Radius * Height;
        }
    }
}
