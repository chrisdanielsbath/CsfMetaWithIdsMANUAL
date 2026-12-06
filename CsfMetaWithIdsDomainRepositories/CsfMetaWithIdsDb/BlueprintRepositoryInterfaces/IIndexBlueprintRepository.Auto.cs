/****************************
 * IIndexBlueprintRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using BlueprintModels = CsfMetaWithIds.Blueprint;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="BlueprintModels.Index" /> entity
    /// </summary>
    public partial interface IIndexBlueprintRepository
        : IReadWriteBlueprintRepository<BlueprintModels.Index>
    {

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Index that is identified by the specified IndexId
        /// </summary>
        /// <param name="indexId"></param>
        /// <returns></returns>
        BlueprintModels.Index GetByIndexId(int indexId);

        /// <summary>
        /// Gets the unique Index that is identified by the specified IndexId
        /// </summary>
        /// <param name="indexId"></param>
        /// <returns></returns>
        Task<BlueprintModels.Index> GetByIndexIdAsync(int indexId);

        /// <summary>
        /// Gets the unique Index that is identified by the specified ModelName, EntityName, IndexName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        BlueprintModels.Index GetByModelNameEntityNameIndexName(
            string modelName,
            string entityName,
            string indexName);

        /// <summary>
        /// Gets the unique Index that is identified by the specified ModelName, EntityName, IndexName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        Task<BlueprintModels.Index> GetByModelNameEntityNameIndexNameAsync(
            string modelName,
            string entityName,
            string indexName);

        /// <summary>
        /// Gets the unique Index that is identified by the specified EntityId, IndexName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        BlueprintModels.Index GetByEntityIdIndexName(
            int entityId,
            string indexName);

        /// <summary>
        /// Gets the unique Index that is identified by the specified EntityId, IndexName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        Task<BlueprintModels.Index> GetByEntityIdIndexNameAsync(
            int entityId,
            string indexName);

        #endregion
    }
}
