/****************************
 * ILogicalIndexFieldBlueprintRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using BlueprintModels = CsfMetaWithIds.Blueprint;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="BlueprintModels.LogicalIndexField" /> entity
    /// </summary>
    public partial interface ILogicalIndexFieldBlueprintRepository
        : IReadWriteBlueprintRepository<BlueprintModels.LogicalIndexField>
    {

        #region Methods that find objects

        /// <summary>
        /// Gets the unique LogicalIndexField that is identified by the specified LogicalIndexFieldId
        /// </summary>
        /// <param name="logicalIndexFieldId"></param>
        /// <returns></returns>
        BlueprintModels.LogicalIndexField GetByLogicalIndexFieldId(int logicalIndexFieldId);

        /// <summary>
        /// Gets the unique LogicalIndexField that is identified by the specified LogicalIndexFieldId
        /// </summary>
        /// <param name="logicalIndexFieldId"></param>
        /// <returns></returns>
        Task<BlueprintModels.LogicalIndexField> GetByLogicalIndexFieldIdAsync(int logicalIndexFieldId);

        /// <summary>
        /// Gets the unique LogicalIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        BlueprintModels.LogicalIndexField GetByModelNameEntityNameIndexNameFieldName(
            string modelName,
            string entityName,
            string indexName,
            string fieldName);

        /// <summary>
        /// Gets the unique LogicalIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        Task<BlueprintModels.LogicalIndexField> GetByModelNameEntityNameIndexNameFieldNameAsync(
            string modelName,
            string entityName,
            string indexName,
            string fieldName);

        /// <summary>
        /// Gets the unique LogicalIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        BlueprintModels.LogicalIndexField GetByIndexIdFieldId(
            int indexId,
            int fieldId);

        /// <summary>
        /// Gets the unique LogicalIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        Task<BlueprintModels.LogicalIndexField> GetByIndexIdFieldIdAsync(
            int indexId,
            int fieldId);

        #endregion
    }
}
