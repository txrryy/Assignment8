using Geometry.Domain.Cylinder;
using Geometry.Infrastructure.Persistence.EFCore;
using Geometry.Presentation.CubeApi.DTOs;
using Geometry.Presentation.CubeApi.Mappers;
using Microsoft.AspNetCore.Mvc;

namespace Geometry.Presentation.CubeApi.Controllers;

/// <summary>
/// Controller for managing cylinder operations via REST API.
/// Provides endpoints for creating, retrieving, updating, and deleting cylinder entities.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CylinderController : ControllerBase
{
    private readonly ICylinderRepository _cylinderRepository;
    private readonly ILogger<CylinderController> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="CylinderController"/> class.
    /// </summary>
    /// <param name="cylinderRepository">The repository used to manage cylinder data.</param>
    /// <param name="logger">The logger used to record diagnostic information.</param>
    public CylinderController(ICylinderRepository cylinderRepository, ILogger<CylinderController> logger)
    {
        _cylinderRepository = cylinderRepository;
        _logger = logger;
    }

    /// <summary>
    /// Retrieves a cylinder by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the cylinder.</param>
    /// <returns>The requested cylinder, if found.</returns>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CylinderResponse>> GetCylinder(Guid id)
    {
        try
        {
            _logger.LogInformation("Attempting to retrieve cylinder with Id: {CylinderId}", id);

            var cylinder = await _cylinderRepository.GetAsync(id);
            if (cylinder is null)
            {
                _logger.LogWarning("Cylinder with Id {CylinderId} was not found.", id);
                return NotFound($"Cylinder with Id {id} was not found.");
            }

            var response = CylinderDtoMapper.ToDto(cylinder);
            _logger.LogInformation("Cylinder retrieved successfully with Id: {CylinderId}", id);
            return Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error occurred while retrieving cylinder with Id: {CylinderId}", id);
            return StatusCode(500, "An error occurred while retrieving the cylinder.");
        }
    }

    /// <summary>
    /// Creates a new cylinder.
    /// </summary>
    /// <param name="request">The request containing the cylinder dimensions.</param>
    /// <returns>The created cylinder.</returns>
    [HttpPost]
    public async Task<ActionResult<CylinderResponse>> CreateCylinder(CreateCylinderRequest request)
    {
        try
        {
            _logger.LogInformation("Attempting to create a new cylinder.");

            var cylinder = CylinderDtoMapper.ToDomain(request);
            await _cylinderRepository.CreateAsync(cylinder);

            var response = CylinderDtoMapper.ToDto(cylinder);
            _logger.LogInformation("Cylinder created successfully with Id: {CylinderId}", response.Id);

            return CreatedAtAction(nameof(GetCylinder), new { id = response.Id }, response);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            _logger.LogWarning(ex, "Invalid cylinder dimensions provided.");
            return BadRequest("Radius and height must be greater than zero.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error occurred while creating the cylinder.");
            return StatusCode(500, "An error occurred while creating the cylinder.");
        }
    }

    /// <summary>
    /// Updates the dimensions of an existing cylinder.
    /// </summary>
    /// <param name="id">The identifier of the cylinder to update.</param>
    /// <param name="request">The new cylinder dimensions.</param>
    /// <returns>No content if the update succeeds.</returns>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateCylinder(Guid id, UpdateCylinderRequest request)
    {
        try
        {
            _logger.LogInformation("Attempting to update cylinder with Id: {CylinderId}", id);

            var cylinder = await _cylinderRepository.GetAsync(id);
            if (cylinder is null)
            {
                _logger.LogWarning("Cylinder with Id {CylinderId} was not found.", id);
                return NotFound($"Cylinder with Id {id} was not found.");
            }

            cylinder.UpdateDimensions(request.Radius, request.Height);
            await _cylinderRepository.UpdateAsync(cylinder);

            _logger.LogInformation("Cylinder updated successfully with Id: {CylinderId}", id);
            return NoContent();
        }
        catch (ArgumentOutOfRangeException ex)
        {
            _logger.LogWarning(ex, "Invalid cylinder dimensions provided for update.");
            return BadRequest("Radius and height must be greater than zero.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error occurred while updating cylinder with Id: {CylinderId}", id);
            return StatusCode(500, "An error occurred while updating the cylinder.");
        }
    }

    /// <summary>
    /// Deletes a cylinder with the specified identifier.
    /// </summary>
    /// <param name="id">The identifier of the cylinder to delete.</param>
    /// <returns>No content if the delete succeeds.</returns>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteCylinder(Guid id)
    {
        try
        {
            _logger.LogInformation("Attempting to delete cylinder with Id: {CylinderId}", id);

            var existing = await _cylinderRepository.GetAsync(id);
            if (existing is null)
            {
                _logger.LogWarning("Cylinder with Id {CylinderId} was not found.", id);
                return NotFound($"Cylinder with Id {id} was not found.");
            }

            await _cylinderRepository.DeleteAsync(id);

            _logger.LogInformation("Cylinder deleted successfully with Id: {CylinderId}", id);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error occurred while deleting cylinder with Id: {CylinderId}", id);
            return StatusCode(500, "An error occurred while deleting the cylinder.");
        }
    }
}
