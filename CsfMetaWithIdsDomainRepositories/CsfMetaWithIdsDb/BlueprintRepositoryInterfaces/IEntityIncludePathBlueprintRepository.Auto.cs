/****************************
 * IEntityIncludePathBlueprintRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using BlueprintModels = CsfMetaWithIds.Blueprint;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="BlueprintModels.EntityIncludePath" /> entity
    /// </summary>
    public partial interface IEntityIncludePathBlueprintRepository
        : IReadWriteBlueprintRepository<BlueprintModels.EntityIncludePath>
    {

        #region Methods that find objects

        /// <summary>
        /// Gets the unique EntityIncludePath that is identified by the specified EntityIncludePathId
        /// </summary>
        /// <param name="entityIncludePathId"></param>
        /// <returns></returns>
        BlueprintModels.EntityIncludePath GetByEntityIncludePathId(int entityIncludePathId);

        /// <summary>
        /// Gets the unique EntityIncludePath that is identified by the specified EntityIncludePathId
        /// </summary>
        /// <param name="entityIncludePathId"></param>
        /// <returns></returns>
        Task<BlueprintModels.EntityIncludePath> GetByEntityIncludePathIdAsync(int entityIncludePathId);

        /// <summary>
        /// Gets the unique EntityIncludePath that is identified by the specified ModelName, EntityName, IncludePath
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        BlueprintModels.EntityIncludePath GetByModelNameEntityNameIncludePath(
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
        Task<BlueprintModels.EntityIncludePath> GetByModelNameEntityNameIncludePathAsync(
            string modelName,
            string entityName,
            string includePath);

        /// <summary>
        /// Gets the unique EntityIncludePath that is identified by the specified EntityId, IncludePath
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        BlueprintModels.EntityIncludePath GetByEntityIdIncludePath(
            int entityId,
            string includePath);

        /// <summary>
        /// Gets the unique EntityIncludePath that is identified by the specified EntityId, IncludePath
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="includePath"></param>
        /// <returns></returns>
        Task<BlueprintModels.EntityIncludePath> GetByEntityIdIncludePathAsync(
            int entityId,
            string includePath);

        #endregion
    }
}
