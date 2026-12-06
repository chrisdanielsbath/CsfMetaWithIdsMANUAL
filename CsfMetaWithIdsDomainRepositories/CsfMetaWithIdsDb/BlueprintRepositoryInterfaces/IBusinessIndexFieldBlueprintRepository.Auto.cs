/****************************
 * IBusinessIndexFieldBlueprintRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using BlueprintModels = CsfMetaWithIds.Blueprint;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="BlueprintModels.BusinessIndexField" /> entity
    /// </summary>
    public partial interface IBusinessIndexFieldBlueprintRepository
        : IReadWriteBlueprintRepository<BlueprintModels.BusinessIndexField>
    {

        #region Methods that find objects

        /// <summary>
        /// Gets the unique BusinessIndexField that is identified by the specified BusinessIndexFieldId
        /// </summary>
        /// <param name="businessIndexFieldId"></param>
        /// <returns></returns>
        BlueprintModels.BusinessIndexField GetByBusinessIndexFieldId(int businessIndexFieldId);

        /// <summary>
        /// Gets the unique BusinessIndexField that is identified by the specified BusinessIndexFieldId
        /// </summary>
        /// <param name="businessIndexFieldId"></param>
        /// <returns></returns>
        Task<BlueprintModels.BusinessIndexField> GetByBusinessIndexFieldIdAsync(int businessIndexFieldId);

        /// <summary>
        /// Gets the unique BusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        BlueprintModels.BusinessIndexField GetByModelNameEntityNameIndexNameFieldName(
            string modelName,
            string entityName,
            string indexName,
            string fieldName);

        /// <summary>
        /// Gets the unique BusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        Task<BlueprintModels.BusinessIndexField> GetByModelNameEntityNameIndexNameFieldNameAsync(
            string modelName,
            string entityName,
            string indexName,
            string fieldName);

        /// <summary>
        /// Gets the unique BusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        BlueprintModels.BusinessIndexField GetByIndexIdFieldId(
            int indexId,
            int fieldId);

        /// <summary>
        /// Gets the unique BusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        Task<BlueprintModels.BusinessIndexField> GetByIndexIdFieldIdAsync(
            int indexId,
            int fieldId);

        #endregion
    }
}
