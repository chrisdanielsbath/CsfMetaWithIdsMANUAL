/****************************
 * IEntityIncludePathRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="DbEntities.EntityIncludePath" /> entity
    /// </summary>
    public partial interface IEntityIncludePathRepository
        : ICsfMetaWithIdsDbRepository<DbEntities.EntityIncludePath>
    {

        #region Methods that return Ids

        /// <summary>
        /// Gets the EntityIncludePathId of the unique EntityIncludePath that is identified by the specified ModelName, EntityName, IncludePath
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        int GetEntityIncludePathIdByModelNameEntityNameIncludePath(
            string modelName,
            string entityName,
            string includePath);

        /// <summary>
        /// Gets the EntityIncludePathId of the unique EntityIncludePath that is identified by the specified ModelName, EntityName, IncludePath
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        Task<int> GetEntityIncludePathIdByModelNameEntityNameIncludePathAsync(
            string modelName,
            string entityName,
            string includePath);

        /// <summary>
        /// Gets the EntityIncludePathId of the unique EntityIncludePath that is identified by the specified EntityId, IncludePath
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        int GetEntityIncludePathIdByEntityIdIncludePath(
            int entityId,
            string includePath);

        /// <summary>
        /// Gets the EntityIncludePathId of the unique EntityIncludePath that is identified by the specified EntityId, IncludePath
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        Task<int> GetEntityIncludePathIdByEntityIdIncludePathAsync(
            int entityId,
            string includePath);

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique EntityIncludePath that is identified by the specified EntityIncludePathId
        /// </summary>
        /// <param name="entityIncludePathId"></param>
        /// <returns></returns>
        DbEntities.EntityIncludePath GetByEntityIncludePathId(int? entityIncludePathId);

        /// <summary>
        /// Gets the unique EntityIncludePath that is identified by the specified EntityIncludePathId
        /// </summary>
        /// <param name="entityIncludePathId"></param>
        /// <returns></returns>
        Task<DbEntities.EntityIncludePath> GetByEntityIncludePathIdAsync(int? entityIncludePathId);

        /// <summary>
        /// Gets the unique Rich EntityIncludePath that is identified by the specified EntityIncludePathId
        /// </summary>
        /// <param name="entityIncludePathId"></param>
        /// <returns></returns>
        DbEntities.EntityIncludePath GetRichEntityByEntityIncludePathId(int? entityIncludePathId);

        /// <summary>
        /// Gets the unique Rich EntityIncludePath that is identified by the specified EntityIncludePathId
        /// </summary>
        /// <param name="entityIncludePathId"></param>
        /// <returns></returns>
        Task<DbEntities.EntityIncludePath> GetRichEntityByEntityIncludePathIdAsync(int? entityIncludePathId);

        /// <summary>
        /// Gets the unique EntityIncludePath that is identified by the specified ModelName, EntityName, IncludePath
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        DbEntities.EntityIncludePath GetByModelNameEntityNameIncludePath(
            string modelName,
            string entityName,
            string includePath);

        /// <summary>
        /// Gets the unique EntityIncludePath that is identified by the specified ModelName, EntityName, IncludePath
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        Task<DbEntities.EntityIncludePath> GetByModelNameEntityNameIncludePathAsync(
            string modelName,
            string entityName,
            string includePath);

        /// <summary>
        /// Gets the unique Rich EntityIncludePath that is identified by the specified ModelName, EntityName, IncludePath
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        DbEntities.EntityIncludePath GetRichEntityByModelNameEntityNameIncludePath(
            string modelName,
            string entityName,
            string includePath);

        /// <summary>
        /// Gets the unique Rich EntityIncludePath that is identified by the specified ModelName, EntityName, IncludePath
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        Task<DbEntities.EntityIncludePath> GetRichEntityByModelNameEntityNameIncludePathAsync(
            string modelName,
            string entityName,
            string includePath);

        /// <summary>
        /// Gets the unique EntityIncludePath that is identified by the specified EntityId, IncludePath
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        DbEntities.EntityIncludePath GetByEntityIdIncludePath(
            int? entityId,
            string includePath);

        /// <summary>
        /// Gets the unique EntityIncludePath that is identified by the specified EntityId, IncludePath
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        Task<DbEntities.EntityIncludePath> GetByEntityIdIncludePathAsync(
            int? entityId,
            string includePath);

        /// <summary>
        /// Gets the unique Rich EntityIncludePath that is identified by the specified EntityId, IncludePath
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        DbEntities.EntityIncludePath GetRichEntityByEntityIdIncludePath(
            int? entityId,
            string includePath);

        /// <summary>
        /// Gets the unique Rich EntityIncludePath that is identified by the specified EntityId, IncludePath
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        Task<DbEntities.EntityIncludePath> GetRichEntityByEntityIdIncludePathAsync(
            int? entityId,
            string includePath);

        #endregion
    }
}
