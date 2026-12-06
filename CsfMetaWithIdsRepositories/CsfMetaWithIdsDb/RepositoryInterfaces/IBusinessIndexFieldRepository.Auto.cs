/****************************
 * IBusinessIndexFieldRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="DbEntities.BusinessIndexField" /> entity
    /// </summary>
    public partial interface IBusinessIndexFieldRepository
        : ICsfMetaWithIdsDbRepository<DbEntities.BusinessIndexField>
    {

        #region Methods that return Ids

        /// <summary>
        /// Gets the BusinessIndexFieldId of the unique BusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        int GetBusinessIndexFieldIdByModelNameEntityNameIndexNameFieldName(
            string modelName,
            string entityName,
            string indexName,
            string fieldName);

        /// <summary>
        /// Gets the BusinessIndexFieldId of the unique BusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        Task<int> GetBusinessIndexFieldIdByModelNameEntityNameIndexNameFieldNameAsync(
            string modelName,
            string entityName,
            string indexName,
            string fieldName);

        /// <summary>
        /// Gets the BusinessIndexFieldId of the unique BusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        int GetBusinessIndexFieldIdByIndexIdFieldId(
            int indexId,
            int fieldId);

        /// <summary>
        /// Gets the BusinessIndexFieldId of the unique BusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        Task<int> GetBusinessIndexFieldIdByIndexIdFieldIdAsync(
            int indexId,
            int fieldId);

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique BusinessIndexField that is identified by the specified BusinessIndexFieldId
        /// </summary>
        /// <param name="businessIndexFieldId"></param>
        /// <returns></returns>
        DbEntities.BusinessIndexField GetByBusinessIndexFieldId(int? businessIndexFieldId);

        /// <summary>
        /// Gets the unique BusinessIndexField that is identified by the specified BusinessIndexFieldId
        /// </summary>
        /// <param name="businessIndexFieldId"></param>
        /// <returns></returns>
        Task<DbEntities.BusinessIndexField> GetByBusinessIndexFieldIdAsync(int? businessIndexFieldId);

        /// <summary>
        /// Gets the unique Rich BusinessIndexField that is identified by the specified BusinessIndexFieldId
        /// </summary>
        /// <param name="businessIndexFieldId"></param>
        /// <returns></returns>
        DbEntities.BusinessIndexField GetRichEntityByBusinessIndexFieldId(int? businessIndexFieldId);

        /// <summary>
        /// Gets the unique Rich BusinessIndexField that is identified by the specified BusinessIndexFieldId
        /// </summary>
        /// <param name="businessIndexFieldId"></param>
        /// <returns></returns>
        Task<DbEntities.BusinessIndexField> GetRichEntityByBusinessIndexFieldIdAsync(int? businessIndexFieldId);

        /// <summary>
        /// Gets the unique BusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        DbEntities.BusinessIndexField GetByModelNameEntityNameIndexNameFieldName(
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
        Task<DbEntities.BusinessIndexField> GetByModelNameEntityNameIndexNameFieldNameAsync(
            string modelName,
            string entityName,
            string indexName,
            string fieldName);

        /// <summary>
        /// Gets the unique Rich BusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        DbEntities.BusinessIndexField GetRichEntityByModelNameEntityNameIndexNameFieldName(
            string modelName,
            string entityName,
            string indexName,
            string fieldName);

        /// <summary>
        /// Gets the unique Rich BusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        Task<DbEntities.BusinessIndexField> GetRichEntityByModelNameEntityNameIndexNameFieldNameAsync(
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
        DbEntities.BusinessIndexField GetByIndexIdFieldId(
            int? indexId,
            int? fieldId);

        /// <summary>
        /// Gets the unique BusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        Task<DbEntities.BusinessIndexField> GetByIndexIdFieldIdAsync(
            int? indexId,
            int? fieldId);

        /// <summary>
        /// Gets the unique Rich BusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        DbEntities.BusinessIndexField GetRichEntityByIndexIdFieldId(
            int? indexId,
            int? fieldId);

        /// <summary>
        /// Gets the unique Rich BusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        Task<DbEntities.BusinessIndexField> GetRichEntityByIndexIdFieldIdAsync(
            int? indexId,
            int? fieldId);

        #endregion
    }
}
