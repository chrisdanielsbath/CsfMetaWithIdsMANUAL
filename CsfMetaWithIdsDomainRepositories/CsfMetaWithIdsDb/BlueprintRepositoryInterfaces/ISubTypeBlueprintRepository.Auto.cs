/****************************
 * ISubTypeBlueprintRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using BlueprintModels = CsfMetaWithIds.Blueprint;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="BlueprintModels.SubType" /> entity
    /// </summary>
    public partial interface ISubTypeBlueprintRepository
        : IReadWriteBlueprintRepository<BlueprintModels.SubType>
    {

        #region Methods that find objects

        /// <summary>
        /// Gets the unique SubType that is identified by the specified SubTypeId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <returns></returns>
        BlueprintModels.SubType GetBySubTypeId(int subTypeId);

        /// <summary>
        /// Gets the unique SubType that is identified by the specified SubTypeId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <returns></returns>
        Task<BlueprintModels.SubType> GetBySubTypeIdAsync(int subTypeId);

        /// <summary>
        /// Gets the unique SubType that is identified by the specified ModelName, EntityName, SubTypeName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        BlueprintModels.SubType GetByModelNameEntityNameSubTypeName(
            string modelName,
            string entityName,
            string subTypeName);

        /// <summary>
        /// Gets the unique SubType that is identified by the specified ModelName, EntityName, SubTypeName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        Task<BlueprintModels.SubType> GetByModelNameEntityNameSubTypeNameAsync(
            string modelName,
            string entityName,
            string subTypeName);

        /// <summary>
        /// Gets the unique SubType that is identified by the specified EntityId, SubTypeName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        BlueprintModels.SubType GetByEntityIdSubTypeName(
            int entityId,
            string subTypeName);

        /// <summary>
        /// Gets the unique SubType that is identified by the specified EntityId, SubTypeName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        Task<BlueprintModels.SubType> GetByEntityIdSubTypeNameAsync(
            int entityId,
            string subTypeName);

        #endregion
    }
}
