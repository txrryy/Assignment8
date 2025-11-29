using Geometry.Domain.Cylinder;
using Geometry.Infrastructure.Persistence.EFCore;
using Xunit;

namespace Geometry.Infrastructure.Tests;

public class CylinderMapperTests
{
    [Fact]
    public void ToDBO_WithValidCylinder_ShouldMapCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var radius = 2.5;
        var height = 4.0;
        var cylinder = new Cylinder(id, radius, height);

        // Act
        var dbo = CylinderMapper.ToDBO(cylinder);

        // Assert
        Assert.Equal(id, dbo.Id);
        Assert.Equal(radius, dbo.Radius);
        Assert.Equal(height, dbo.Height);
    }

    [Fact]
    public void ToDomain_WithValidDBO_ShouldMapCorrectly()
    {
        // Arrange
        var id = Guid.NewGuid();
        var radius = 3.0;
        var height = 5.0;
        var dbo = new CylinderDBO
        {
            Id = id,
            Radius = radius,
            Height = height
        };

        // Act
        var cylinder = CylinderMapper.ToDomain(dbo);

        // Assert
        Assert.Equal(id, cylinder.Id);
        Assert.Equal(radius, cylinder.Radius);
        Assert.Equal(height, cylinder.Height);
    }
}
