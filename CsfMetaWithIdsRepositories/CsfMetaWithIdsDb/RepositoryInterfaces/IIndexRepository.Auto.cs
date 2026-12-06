/****************************
 * IIndexRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="DbEntities.Index" /> entity
    /// </summary>
    public partial interface IIndexRepository
        : ICsfMetaWithIdsDbRepository<DbEntities.Index>
    {

        #region Methods that return Ids

        /// <summary>
        /// Gets the IndexId of the unique Index that is identified by the specified ModelName, EntityName, IndexName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        int GetIndexIdByModelNameEntityNameIndexName(
            string modelName,
            string entityName,
            string indexName);

        /// <summary>
        /// Gets the IndexId of the unique Index that is identified by the specified ModelName, EntityName, IndexName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        Task<int> GetIndexIdByModelNameEntityNameIndexNameAsync(
            string modelName,
            string entityName,
            string indexName);

        /// <summary>
        /// Gets the IndexId of the unique Index that is identified by the specified EntityId, IndexName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        int GetIndexIdByEntityIdIndexName(
            int entityId,
            string indexName);

        /// <summary>
        /// Gets the IndexId of the unique Index that is identified by the specified EntityId, IndexName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        Task<int> GetIndexIdByEntityIdIndexNameAsync(
            int entityId,
            string indexName);

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Index that is identified by the specified IndexId
        /// </summary>
        /// <param name="indexId"></param>
        /// <returns></returns>
        DbEntities.Index GetByIndexId(int? indexId);

        /// <summary>
        /// Gets the unique Index that is identified by the specified IndexId
        /// </summary>
        /// <param name="indexId"></param>
        /// <returns></returns>
        Task<DbEntities.Index> GetByIndexIdAsync(int? indexId);

        /// <summary>
        /// Gets the unique Rich Index that is identified by the specified IndexId
        /// </summary>
        /// <param name="indexId"></param>
        /// <returns></returns>
        DbEntities.Index GetRichEntityByIndexId(int? indexId);

        /// <summary>
        /// Gets the unique Rich Index that is identified by the specified IndexId
        /// </summary>
        /// <param name="indexId"></param>
        /// <returns></returns>
        Task<DbEntities.Index> GetRichEntityByIndexIdAsync(int? indexId);

        /// <summary>
        /// Gets the unique Index that is identified by the specified ModelName, EntityName, IndexName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        DbEntities.Index GetByModelNameEntityNameIndexName(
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
        Task<DbEntities.Index> GetByModelNameEntityNameIndexNameAsync(
            string modelName,
            string entityName,
            string indexName);

        /// <summary>
        /// Gets the unique Rich Index that is identified by the specified ModelName, EntityName, IndexName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        DbEntities.Index GetRichEntityByModelNameEntityNameIndexName(
            string modelName,
            string entityName,
            string indexName);

        /// <summary>
        /// Gets the unique Rich Index that is identified by the specified ModelName, EntityName, IndexName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        Task<DbEntities.Index> GetRichEntityByModelNameEntityNameIndexNameAsync(
            string modelName,
            string entityName,
            string indexName);

        /// <summary>
        /// Gets the unique Index that is identified by the specified EntityId, IndexName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        DbEntities.Index GetByEntityIdIndexName(
            int? entityId,
            string indexName);

        /// <summary>
        /// Gets the unique Index that is identified by the specified EntityId, IndexName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        Task<DbEntities.Index> GetByEntityIdIndexNameAsync(
            int? entityId,
            string indexName);

        /// <summary>
        /// Gets the unique Rich Index that is identified by the specified EntityId, IndexName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        DbEntities.Index GetRichEntityByEntityIdIndexName(
            int? entityId,
            string indexName);

        /// <summary>
        /// Gets the unique Rich Index that is identified by the specified EntityId, IndexName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="indexName"></param>
        /// <returns></returns>
        Task<DbEntities.Index> GetRichEntityByEntityIdIndexNameAsync(
            int? entityId,
            string indexName);

        #endregion
    }
}
