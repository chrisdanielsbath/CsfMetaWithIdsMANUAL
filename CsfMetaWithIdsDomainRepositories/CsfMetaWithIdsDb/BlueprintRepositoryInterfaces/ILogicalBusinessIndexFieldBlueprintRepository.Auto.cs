/****************************
 * ILogicalBusinessIndexFieldBlueprintRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using BlueprintModels = CsfMetaWithIds.Blueprint;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="BlueprintModels.LogicalBusinessIndexField" /> entity
    /// </summary>
    public partial interface ILogicalBusinessIndexFieldBlueprintRepository
        : IReadWriteBlueprintRepository<BlueprintModels.LogicalBusinessIndexField>
    {

        #region Methods that find objects

        /// <summary>
        /// Gets the unique LogicalBusinessIndexField that is identified by the specified LogicalBusinessIndexFieldId
        /// </summary>
        /// <param name="logicalBusinessIndexFieldId"></param>
        /// <returns></returns>
        BlueprintModels.LogicalBusinessIndexField GetByLogicalBusinessIndexFieldId(int logicalBusinessIndexFieldId);

        /// <summary>
        /// Gets the unique LogicalBusinessIndexField that is identified by the specified LogicalBusinessIndexFieldId
        /// </summary>
        /// <param name="logicalBusinessIndexFieldId"></param>
        /// <returns></returns>
        Task<BlueprintModels.LogicalBusinessIndexField> GetByLogicalBusinessIndexFieldIdAsync(int logicalBusinessIndexFieldId);

        /// <summary>
        /// Gets the unique LogicalBusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        BlueprintModels.LogicalBusinessIndexField GetByModelNameEntityNameIndexNameFieldName(
            string modelName,
            string entityName,
            string indexName,
            string fieldName);

        /// <summary>
        /// Gets the unique LogicalBusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        Task<BlueprintModels.LogicalBusinessIndexField> GetByModelNameEntityNameIndexNameFieldNameAsync(
            string modelName,
            string entityName,
            string indexName,
            string fieldName);

        /// <summary>
        /// Gets the unique LogicalBusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        BlueprintModels.LogicalBusinessIndexField GetByIndexIdFieldId(
            int indexId,
            int fieldId);

        /// <summary>
        /// Gets the unique LogicalBusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        Task<BlueprintModels.LogicalBusinessIndexField> GetByIndexIdFieldIdAsync(
            int indexId,
            int fieldId);

        #endregion
    }
}
