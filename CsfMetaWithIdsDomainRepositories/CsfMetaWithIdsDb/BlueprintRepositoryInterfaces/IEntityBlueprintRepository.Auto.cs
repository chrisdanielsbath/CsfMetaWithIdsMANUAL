/****************************
 * IEntityBlueprintRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using BlueprintModels = CsfMetaWithIds.Blueprint;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="BlueprintModels.Entity" /> entity
    /// </summary>
    public partial interface IEntityBlueprintRepository
        : IReadWriteBlueprintRepository<BlueprintModels.Entity>
    {

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Entity that is identified by the specified EntityId
        /// </summary>
        /// <param name="entityId"></param>
        /// <returns></returns>
        BlueprintModels.Entity GetByEntityId(int entityId);

        /// <summary>
        /// Gets the unique Entity that is identified by the specified EntityId
        /// </summary>
        /// <param name="entityId"></param>
        /// <returns></returns>
        Task<BlueprintModels.Entity> GetByEntityIdAsync(int entityId);

        /// <summary>
        /// Gets the unique Entity that is identified by the specified ModelName, EntityName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        BlueprintModels.Entity GetByModelNameEntityName(
            string modelName,
            string entityName);

        /// <summary>
        /// Gets the unique Entity that is identified by the specified ModelName, EntityName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        Task<BlueprintModels.Entity> GetByModelNameEntityNameAsync(
            string modelName,
            string entityName);

        /// <summary>
        /// Gets the unique Entity that is identified by the specified ModelId, EntityName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        BlueprintModels.Entity GetByModelIdEntityName(
            int modelId,
            string entityName);

        /// <summary>
        /// Gets the unique Entity that is identified by the specified ModelId, EntityName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="entityName"></param>
        /// <returns></returns>
        Task<BlueprintModels.Entity> GetByModelIdEntityNameAsync(
            int modelId,
            string entityName);

        #endregion
    }
}
