/****************************
 * IIndexFieldBlueprintRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using BlueprintModels = CsfMetaWithIds.Blueprint;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="BlueprintModels.IndexField" /> entity
    /// </summary>
    public partial interface IIndexFieldBlueprintRepository
        : IReadWriteBlueprintRepository<BlueprintModels.IndexField>
    {

        #region Methods that find objects

        /// <summary>
        /// Gets the unique IndexField that is identified by the specified IndexFieldId
        /// </summary>
        /// <param name="indexFieldId"></param>
        /// <returns></returns>
        BlueprintModels.IndexField GetByIndexFieldId(int indexFieldId);

        /// <summary>
        /// Gets the unique IndexField that is identified by the specified IndexFieldId
        /// </summary>
        /// <param name="indexFieldId"></param>
        /// <returns></returns>
        Task<BlueprintModels.IndexField> GetByIndexFieldIdAsync(int indexFieldId);

        /// <summary>
        /// Gets the unique IndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        BlueprintModels.IndexField GetByModelNameEntityNameIndexNameFieldName(
            string modelName,
            string entityName,
            string indexName,
            string fieldName);

        /// <summary>
        /// Gets the unique IndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        Task<BlueprintModels.IndexField> GetByModelNameEntityNameIndexNameFieldNameAsync(
            string modelName,
            string entityName,
            string indexName,
            string fieldName);

        /// <summary>
        /// Gets the unique IndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        BlueprintModels.IndexField GetByIndexIdFieldId(
            int indexId,
            int fieldId);

        /// <summary>
        /// Gets the unique IndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        Task<BlueprintModels.IndexField> GetByIndexIdFieldIdAsync(
            int indexId,
            int fieldId);

        #endregion
    }
}
