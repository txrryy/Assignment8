namespace Geometry.Presentation.CubeApi.DTOs;

/// <summary>
/// Data Transfer Object for updating an existing cylinder.
/// Represents the request payload for the PUT /cylinder/{id} endpoint.
/// </summary>
public class UpdateCylinderRequest
{
    /// <summary>
    /// Gets or sets the new radius of the cylinder.
    /// Must be greater than 0.
    /// </summary>
    public double Radius { get; set; }

    /// <summary>
    /// Gets or sets the new height of the cylinder.
    /// Must be greater than 0.
    /// </summary>
    public double Height { get; set; }
}
