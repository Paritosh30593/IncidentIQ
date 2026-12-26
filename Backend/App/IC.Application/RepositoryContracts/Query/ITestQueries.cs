using System.Threading;
using System.Threading.Tasks;
using TestEntity = IC.Domain.Entities.Test;

namespace IC.Application.RepositoryContracts.Query
{
    public interface ITestQueries
    {
        /// <summary>
        /// Retrieves the first test entity from the database.
        /// </summary>
        /// <param name="cancellationToken">A token to cancel the operation.</param>
        /// <returns>The first test entity if found; otherwise, null.</returns>
        Task<TestEntity> GetAsync(CancellationToken cancellationToken = default);
    }
}
