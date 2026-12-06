/****************************
 * IIndexFieldRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="DbEntities.IndexField" /> entity
    /// </summary>
    public partial interface IIndexFieldRepository
        : ICsfMetaWithIdsDbRepository<DbEntities.IndexField>
    {

        #region Methods that return Ids

        /// <summary>
        /// Gets the IndexFieldId of the unique IndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        int GetIndexFieldIdByModelNameEntityNameIndexNameFieldName(
            string modelName,
            string entityName,
            string indexName,
            string fieldName);

        /// <summary>
        /// Gets the IndexFieldId of the unique IndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        Task<int> GetIndexFieldIdByModelNameEntityNameIndexNameFieldNameAsync(
            string modelName,
            string entityName,
            string indexName,
            string fieldName);

        /// <summary>
        /// Gets the IndexFieldId of the unique IndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        int GetIndexFieldIdByIndexIdFieldId(
            int indexId,
            int fieldId);

        /// <summary>
        /// Gets the IndexFieldId of the unique IndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        Task<int> GetIndexFieldIdByIndexIdFieldIdAsync(
            int indexId,
            int fieldId);

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique IndexField that is identified by the specified IndexFieldId
        /// </summary>
        /// <param name="indexFieldId"></param>
        /// <returns></returns>
        DbEntities.IndexField GetByIndexFieldId(int? indexFieldId);

        /// <summary>
        /// Gets the unique IndexField that is identified by the specified IndexFieldId
        /// </summary>
        /// <param name="indexFieldId"></param>
        /// <returns></returns>
        Task<DbEntities.IndexField> GetByIndexFieldIdAsync(int? indexFieldId);

        /// <summary>
        /// Gets the unique Rich IndexField that is identified by the specified IndexFieldId
        /// </summary>
        /// <param name="indexFieldId"></param>
        /// <returns></returns>
        DbEntities.IndexField GetRichEntityByIndexFieldId(int? indexFieldId);

        /// <summary>
        /// Gets the unique Rich IndexField that is identified by the specified IndexFieldId
        /// </summary>
        /// <param name="indexFieldId"></param>
        /// <returns></returns>
        Task<DbEntities.IndexField> GetRichEntityByIndexFieldIdAsync(int? indexFieldId);

        /// <summary>
        /// Gets the unique IndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        DbEntities.IndexField GetByModelNameEntityNameIndexNameFieldName(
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
        Task<DbEntities.IndexField> GetByModelNameEntityNameIndexNameFieldNameAsync(
            string modelName,
            string entityName,
            string indexName,
            string fieldName);

        /// <summary>
        /// Gets the unique Rich IndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        DbEntities.IndexField GetRichEntityByModelNameEntityNameIndexNameFieldName(
            string modelName,
            string entityName,
            string indexName,
            string fieldName);

        /// <summary>
        /// Gets the unique Rich IndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        Task<DbEntities.IndexField> GetRichEntityByModelNameEntityNameIndexNameFieldNameAsync(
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
        DbEntities.IndexField GetByIndexIdFieldId(
            int? indexId,
            int? fieldId);

        /// <summary>
        /// Gets the unique IndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        Task<DbEntities.IndexField> GetByIndexIdFieldIdAsync(
            int? indexId,
            int? fieldId);

        /// <summary>
        /// Gets the unique Rich IndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        DbEntities.IndexField GetRichEntityByIndexIdFieldId(
            int? indexId,
            int? fieldId);

        /// <summary>
        /// Gets the unique Rich IndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        Task<DbEntities.IndexField> GetRichEntityByIndexIdFieldIdAsync(
            int? indexId,
            int? fieldId);

        #endregion
    }
}
