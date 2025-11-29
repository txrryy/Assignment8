using Geometry.Domain.Cylinder;
using Geometry.Infrastructure.Persistence.EFCore;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Geometry.Infrastructure.Tests;

public class CylinderRepositoryTests
{
    private GeometryDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<GeometryDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new GeometryDbContext(options);
    }

    [Fact]
    public async Task CreateAsync_ShouldPersistCylinder()
    {
        // Arrange
        using var context = CreateContext();
        var repository = new CylinderRepository(context);
        var cylinder = new Cylinder(2.5, 4.0);

        // Act
        await repository.CreateAsync(cylinder);
        var result = await repository.GetAsync(cylinder.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(cylinder.Id, result!.Id);
        Assert.Equal(cylinder.Radius, result.Radius);
        Assert.Equal(cylinder.Height, result.Height);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyExistingCylinder()
    {
        // Arrange
        using var context = CreateContext();
        var repository = new CylinderRepository(context);
        var cylinder = new Cylinder(2.0, 3.0);
        await repository.CreateAsync(cylinder);

        // Act
        cylinder.UpdateDimensions(4.0, 6.0);
        await repository.UpdateAsync(cylinder);
        var result = await repository.GetAsync(cylinder.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(4.0, result!.Radius);
        Assert.Equal(6.0, result.Height);
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveCylinder()
    {
        // Arrange
        using var context = CreateContext();
        var repository = new CylinderRepository(context);
        var cylinder = new Cylinder(2.0, 3.0);
        await repository.CreateAsync(cylinder);

        // Act
        await repository.DeleteAsync(cylinder.Id);
        var result = await repository.GetAsync(cylinder.Id);

        // Assert
        Assert.Null(result);
    }
}
