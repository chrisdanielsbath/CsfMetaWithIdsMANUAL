/****************************
 * IFieldBlueprintRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using BlueprintModels = CsfMetaWithIds.Blueprint;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="BlueprintModels.Field" /> entity
    /// </summary>
    public partial interface IFieldBlueprintRepository
        : IReadWriteBlueprintRepository<BlueprintModels.Field>
    {

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Field that is identified by the specified FieldId
        /// </summary>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        BlueprintModels.Field GetByFieldId(int fieldId);

        /// <summary>
        /// Gets the unique Field that is identified by the specified FieldId
        /// </summary>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        Task<BlueprintModels.Field> GetByFieldIdAsync(int fieldId);

        /// <summary>
        /// Gets the unique Field that is identified by the specified ModelName, EntityName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        BlueprintModels.Field GetByModelNameEntityNameFieldName(
            string modelName,
            string entityName,
            string fieldName);

        /// <summary>
        /// Gets the unique Field that is identified by the specified ModelName, EntityName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        Task<BlueprintModels.Field> GetByModelNameEntityNameFieldNameAsync(
            string modelName,
            string entityName,
            string fieldName);

        /// <summary>
        /// Gets the unique Field that is identified by the specified EntityId, FieldName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        BlueprintModels.Field GetByEntityIdFieldName(
            int entityId,
            string fieldName);

        /// <summary>
        /// Gets the unique Field that is identified by the specified EntityId, FieldName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        Task<BlueprintModels.Field> GetByEntityIdFieldNameAsync(
            int entityId,
            string fieldName);

        #endregion
    }
}
