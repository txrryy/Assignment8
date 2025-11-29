using System;
using System.Threading.Tasks;
using Geometry.Domain.Cylinder;
using Geometry.Presentation.CubeApi.Controllers;
using Geometry.Presentation.CubeApi.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Geometry.Presentation.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="CylinderController"/> REST API.
    /// Verifies behavior for the Create, Read, Update, and Delete endpoints.
    /// </summary>
    public class CylinderControllerTests
    {
        [Fact]
        public async Task GetCylinder_ReturnsNotFound_WhenCylinderDoesNotExist()
        {
            // Arrange
            var repoMock = new Mock<ICylinderRepository>();
            repoMock.Setup(r => r.GetAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Cylinder?)null);

            var loggerMock = new Mock<ILogger<CylinderController>>();
            var controller = new CylinderController(repoMock.Object, loggerMock.Object);

            // Act
            var result = await controller.GetCylinder(Guid.NewGuid());

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task GetCylinder_ReturnsOk_WhenCylinderExists()
        {
            // Arrange
            var cylinder = new Cylinder(2.5, 5.0);

            var repoMock = new Mock<ICylinderRepository>();
            repoMock.Setup(r => r.GetAsync(cylinder.Id))
                .ReturnsAsync(cylinder);

            var loggerMock = new Mock<ILogger<CylinderController>>();
            var controller = new CylinderController(repoMock.Object, loggerMock.Object);

            // Act
            var result = await controller.GetCylinder(cylinder.Id);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var dto = Assert.IsType<CylinderResponse>(okResult.Value);
            Assert.Equal(cylinder.Id, dto.Id);
            Assert.Equal(cylinder.Radius, dto.Radius);
            Assert.Equal(cylinder.Height, dto.Height);
            Assert.Equal(cylinder.GetVolume(), dto.Volume, precision: 5);
        }

        [Fact]
        public async Task CreateCylinder_ReturnsCreatedAtAction_AndCallsRepository()
        {
            // Arrange
            var repoMock = new Mock<ICylinderRepository>();
            var loggerMock = new Mock<ILogger<CylinderController>>();
            var controller = new CylinderController(repoMock.Object, loggerMock.Object);

            var request = new CreateCylinderRequest
            {
                Radius = 3.0,
                Height = 4.0
            };

            // Act
            var result = await controller.CreateCylinder(request);

            // Assert
            var createdAt = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(CylinderController.GetCylinder), createdAt.ActionName);

            var dto = Assert.IsType<CylinderResponse>(createdAt.Value);
            Assert.Equal(request.Radius, dto.Radius);
            Assert.Equal(request.Height, dto.Height);

            // Verify repository was called once
            repoMock.Verify(r => r.CreateAsync(It.IsAny<Cylinder>()), Times.Once);
        }

        [Fact]
        public async Task UpdateCylinder_ReturnsNotFound_WhenCylinderDoesNotExist()
        {
            // Arrange
            var repoMock = new Mock<ICylinderRepository>();
            repoMock.Setup(r => r.GetAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Cylinder?)null);

            var loggerMock = new Mock<ILogger<CylinderController>>();
            var controller = new CylinderController(repoMock.Object, loggerMock.Object);

            var request = new UpdateCylinderRequest
            {
                Radius = 5.0,
                Height = 10.0
            };

            // Act
            var result = await controller.UpdateCylinder(Guid.NewGuid(), request);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task UpdateCylinder_ReturnsNoContent_WhenUpdateSucceeds()
        {
            // Arrange
            var cylinder = new Cylinder(2.0, 3.0);

            var repoMock = new Mock<ICylinderRepository>();
            repoMock.Setup(r => r.GetAsync(cylinder.Id))
                .ReturnsAsync(cylinder);

            var loggerMock = new Mock<ILogger<CylinderController>>();
            var controller = new CylinderController(repoMock.Object, loggerMock.Object);

            var request = new UpdateCylinderRequest
            {
                Radius = 4.0,
                Height = 6.0
            };

            // Act
            var result = await controller.UpdateCylinder(cylinder.Id, request);

            // Assert
            Assert.IsType<NoContentResult>(result);
            repoMock.Verify(r => r.UpdateAsync(It.Is<Cylinder>(c =>
                c.Id == cylinder.Id &&
                c.Radius == request.Radius &&
                c.Height == request.Height)), Times.Once);
        }

        [Fact]
        public async Task DeleteCylinder_ReturnsNotFound_WhenCylinderDoesNotExist()
        {
            // Arrange
            var repoMock = new Mock<ICylinderRepository>();
            repoMock.Setup(r => r.GetAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Cylinder?)null);

            var loggerMock = new Mock<ILogger<CylinderController>>();
            var controller = new CylinderController(repoMock.Object, loggerMock.Object);

            // Act
            var result = await controller.DeleteCylinder(Guid.NewGuid());

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }

        [Fact]
        public async Task DeleteCylinder_ReturnsNoContent_WhenDeleteSucceeds()
        {
            // Arrange
            var cylinder = new Cylinder(2.0, 3.0);

            var repoMock = new Mock<ICylinderRepository>();
            repoMock.Setup(r => r.GetAsync(cylinder.Id))
                .ReturnsAsync(cylinder);

            var loggerMock = new Mock<ILogger<CylinderController>>();
            var controller = new CylinderController(repoMock.Object, loggerMock.Object);

            // Act
            var result = await controller.DeleteCylinder(cylinder.Id);

            // Assert
            Assert.IsType<NoContentResult>(result);
            repoMock.Verify(r => r.DeleteAsync(cylinder.Id), Times.Once);
        }
    }
}
