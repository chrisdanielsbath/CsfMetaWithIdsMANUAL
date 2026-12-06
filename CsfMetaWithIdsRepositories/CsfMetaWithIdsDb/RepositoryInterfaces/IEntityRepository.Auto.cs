/****************************
 * IEntityRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="DbEntities.Entity" /> entity
    /// </summary>
    public partial interface IEntityRepository
        : ICsfMetaWithIdsDbRepository<DbEntities.Entity>
    {

        #region Methods that return Ids

        /// <summary>
        /// Gets the EntityId of the unique Entity that is identified by the specified ModelName, EntityName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        int GetEntityIdByModelNameEntityName(
            string modelName,
            string entityName);

        /// <summary>
        /// Gets the EntityId of the unique Entity that is identified by the specified ModelName, EntityName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        Task<int> GetEntityIdByModelNameEntityNameAsync(
            string modelName,
            string entityName);

        /// <summary>
        /// Gets the EntityId of the unique Entity that is identified by the specified ModelId, EntityName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        int GetEntityIdByModelIdEntityName(
            int modelId,
            string entityName);

        /// <summary>
        /// Gets the EntityId of the unique Entity that is identified by the specified ModelId, EntityName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        Task<int> GetEntityIdByModelIdEntityNameAsync(
            int modelId,
            string entityName);

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Entity that is identified by the specified EntityId
        /// </summary>
        /// <param name="entityId"></param>
        /// <returns></returns>
        DbEntities.Entity GetByEntityId(int? entityId);

        /// <summary>
        /// Gets the unique Entity that is identified by the specified EntityId
        /// </summary>
        /// <param name="entityId"></param>
        /// <returns></returns>
        Task<DbEntities.Entity> GetByEntityIdAsync(int? entityId);

        /// <summary>
        /// Gets the unique Rich Entity that is identified by the specified EntityId
        /// </summary>
        /// <param name="entityId"></param>
        /// <returns></returns>
        DbEntities.Entity GetRichEntityByEntityId(int? entityId);

        /// <summary>
        /// Gets the unique Rich Entity that is identified by the specified EntityId
        /// </summary>
        /// <param name="entityId"></param>
        /// <returns></returns>
        Task<DbEntities.Entity> GetRichEntityByEntityIdAsync(int? entityId);

        /// <summary>
        /// Gets the unique Entity that is identified by the specified ModelName, EntityName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        DbEntities.Entity GetByModelNameEntityName(
            string modelName,
            string entityName);

        /// <summary>
        /// Gets the unique Entity that is identified by the specified ModelName, EntityName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        Task<DbEntities.Entity> GetByModelNameEntityNameAsync(
            string modelName,
            string entityName);

        /// <summary>
        /// Gets the unique Rich Entity that is identified by the specified ModelName, EntityName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        DbEntities.Entity GetRichEntityByModelNameEntityName(
            string modelName,
            string entityName);

        /// <summary>
        /// Gets the unique Rich Entity that is identified by the specified ModelName, EntityName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        Task<DbEntities.Entity> GetRichEntityByModelNameEntityNameAsync(
            string modelName,
            string entityName);

        /// <summary>
        /// Gets the unique Entity that is identified by the specified ModelId, EntityName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        DbEntities.Entity GetByModelIdEntityName(
            int? modelId,
            string entityName);

        /// <summary>
        /// Gets the unique Entity that is identified by the specified ModelId, EntityName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        Task<DbEntities.Entity> GetByModelIdEntityNameAsync(
            int? modelId,
            string entityName);

        /// <summary>
        /// Gets the unique Rich Entity that is identified by the specified ModelId, EntityName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        DbEntities.Entity GetRichEntityByModelIdEntityName(
            int? modelId,
            string entityName);

        /// <summary>
        /// Gets the unique Rich Entity that is identified by the specified ModelId, EntityName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        Task<DbEntities.Entity> GetRichEntityByModelIdEntityNameAsync(
            int? modelId,
            string entityName);

        #endregion
    }
}
