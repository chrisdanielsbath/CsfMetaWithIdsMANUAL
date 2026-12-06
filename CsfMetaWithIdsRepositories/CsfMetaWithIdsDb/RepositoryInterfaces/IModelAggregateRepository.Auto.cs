/****************************
 * IModelAggregateRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using CsfMetaWithIds.Common;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces
{
    /// <summary>
    /// Aggregate Repository interface for the <see cref="DbEntities.Model" /> entity
    /// </summary>
    public partial interface IModelAggregateRepository
        : IReadableRepository<DbEntities.Model>
    {

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        DbEntities.Model GetByModelId(int modelId);

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        Task<DbEntities.Model> GetByModelIdAsync(int modelId);

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        DbEntities.Model GetByModelName(string modelName);

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        Task<DbEntities.Model> GetByModelNameAsync(string modelName);

        #endregion
    }
}
