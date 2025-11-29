using System;
using Xunit;

namespace Geometry.Domain.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="Geometry.Domain.Cylinder.Cylinder"/> entity.
    /// </summary>
    public class CylinderTests
    {
        [Fact]
        public void Constructor_SetsProperties_WhenArgumentsAreValid()
        {
            // Arrange
            const double radius = 2.0;
            const double height = 5.0;

            // Act
            var cylinder = new Geometry.Domain.Cylinder.Cylinder(radius, height);

            // Assert
            Assert.Equal(radius, cylinder.Radius);
            Assert.Equal(height, cylinder.Height);
            Assert.NotEqual(Guid.Empty, cylinder.Id);
        }

        [Fact]
        public void Constructor_Throws_WhenRadiusIsNonPositive()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new Geometry.Domain.Cylinder.Cylinder(0, 1));
        }

        [Fact]
        public void Constructor_Throws_WhenHeightIsNonPositive()
        {
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new Geometry.Domain.Cylinder.Cylinder(1, 0));
        }

        [Fact]
        public void UpdateDimensions_UpdatesRadiusAndHeight()
        {
            // Arrange
            var cylinder = new Geometry.Domain.Cylinder.Cylinder(2, 3);

            // Act
            cylinder.UpdateDimensions(4, 6);

            // Assert
            Assert.Equal(4, cylinder.Radius);
            Assert.Equal(6, cylinder.Height);
        }

        [Fact]
        public void GetVolume_ReturnsExpectedValue()
        {
            // Arrange
            var cylinder = new Geometry.Domain.Cylinder.Cylinder(2, 3);

            // Act
            var volume = cylinder.GetVolume();

            // Assert
            var expected = Math.PI * 2 * 2 * 3;
            Assert.Equal(expected, volume, precision: 5);
        }
    }
}
