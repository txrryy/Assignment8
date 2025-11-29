using System;
using System.Threading.Tasks;

namespace Geometry.Domain.Cylinder
{
    /// <summary>
    /// Repository abstraction for persisting and retrieving <see cref="Cylinder"/> instances.
    /// </summary>
    public interface ICylinderRepository
    {
        /// <summary>
        /// Retrieves a cylinder by its identifier.
        /// </summary>
        /// <param name="id">The cylinder identifier.</param>
        /// <returns>
        /// A task whose result is the <see cref="Cylinder"/> if found; otherwise, <c>null</c>.
        /// </returns>
        Task<Cylinder?> GetAsync(Guid id);

        /// <summary>
        /// Persists a new cylinder.
        /// </summary>
        /// <param name="cylinder">The cylinder to create.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task CreateAsync(Cylinder cylinder);

        /// <summary>
        /// Persists changes to an existing cylinder.
        /// </summary>
        /// <param name="cylinder">The cylinder to update.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task UpdateAsync(Cylinder cylinder);

        /// <summary>
        /// Deletes a cylinder with the specified identifier.
        /// </summary>
        /// <param name="id">The identifier of the cylinder to delete.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task DeleteAsync(Guid id);
    }
}
