using Geometry.Domain.Cylinder;
using Geometry.Presentation.CubeApi.DTOs;

namespace Geometry.Presentation.CubeApi.Mappers;

/// <summary>
/// Mapper class for converting between Cylinder domain entities and DTOs.
/// Provides bidirectional mapping between domain objects and data transfer objects.
/// </summary>
public static class CylinderDtoMapper
{
    /// <summary>
    /// Converts a Cylinder domain entity to a CylinderResponse DTO.
    /// </summary>
    /// <param name="cylinder">The Cylinder domain entity to convert. Cannot be null.</param>
    /// <returns>A CylinderResponse DTO containing the cylinder's data.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="cylinder"/> is null.</exception>
    public static CylinderResponse ToDto(Cylinder cylinder)
    {
        if (cylinder == null)
        {
            throw new ArgumentNullException(nameof(cylinder));
        }

        return new CylinderResponse
        {
            Id = cylinder.Id,
            Radius = cylinder.Radius,
            Height = cylinder.Height,
            Volume = cylinder.GetVolume()
        };
    }

    /// <summary>
    /// Converts a CreateCylinderRequest DTO to a new Cylinder domain entity.
    /// </summary>
    /// <param name="request">The CreateCylinderRequest DTO to convert. Cannot be null.</param>
    /// <returns>A new Cylinder domain entity with the specified dimensions.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="request"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the radius or height are less than or equal to 0.
    /// </exception>
    public static Cylinder ToDomain(CreateCylinderRequest request)
    {
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        return new Cylinder(request.Radius, request.Height);
    }
}
