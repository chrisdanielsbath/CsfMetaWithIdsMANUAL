/****************************
 * ILogicalBusinessIndexFieldRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="DbEntities.LogicalBusinessIndexField" /> entity
    /// </summary>
    public partial interface ILogicalBusinessIndexFieldRepository
        : ICsfMetaWithIdsDbRepository<DbEntities.LogicalBusinessIndexField>
    {

        #region Methods that return Ids

        /// <summary>
        /// Gets the LogicalBusinessIndexFieldId of the unique LogicalBusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        int GetLogicalBusinessIndexFieldIdByModelNameEntityNameIndexNameFieldName(
            string modelName,
            string entityName,
            string indexName,
            string fieldName);

        /// <summary>
        /// Gets the LogicalBusinessIndexFieldId of the unique LogicalBusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        Task<int> GetLogicalBusinessIndexFieldIdByModelNameEntityNameIndexNameFieldNameAsync(
            string modelName,
            string entityName,
            string indexName,
            string fieldName);

        /// <summary>
        /// Gets the LogicalBusinessIndexFieldId of the unique LogicalBusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        int GetLogicalBusinessIndexFieldIdByIndexIdFieldId(
            int indexId,
            int fieldId);

        /// <summary>
        /// Gets the LogicalBusinessIndexFieldId of the unique LogicalBusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        Task<int> GetLogicalBusinessIndexFieldIdByIndexIdFieldIdAsync(
            int indexId,
            int fieldId);

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique LogicalBusinessIndexField that is identified by the specified LogicalBusinessIndexFieldId
        /// </summary>
        /// <param name="logicalBusinessIndexFieldId"></param>
        /// <returns></returns>
        DbEntities.LogicalBusinessIndexField GetByLogicalBusinessIndexFieldId(int? logicalBusinessIndexFieldId);

        /// <summary>
        /// Gets the unique LogicalBusinessIndexField that is identified by the specified LogicalBusinessIndexFieldId
        /// </summary>
        /// <param name="logicalBusinessIndexFieldId"></param>
        /// <returns></returns>
        Task<DbEntities.LogicalBusinessIndexField> GetByLogicalBusinessIndexFieldIdAsync(int? logicalBusinessIndexFieldId);

        /// <summary>
        /// Gets the unique Rich LogicalBusinessIndexField that is identified by the specified LogicalBusinessIndexFieldId
        /// </summary>
        /// <param name="logicalBusinessIndexFieldId"></param>
        /// <returns></returns>
        DbEntities.LogicalBusinessIndexField GetRichEntityByLogicalBusinessIndexFieldId(int? logicalBusinessIndexFieldId);

        /// <summary>
        /// Gets the unique Rich LogicalBusinessIndexField that is identified by the specified LogicalBusinessIndexFieldId
        /// </summary>
        /// <param name="logicalBusinessIndexFieldId"></param>
        /// <returns></returns>
        Task<DbEntities.LogicalBusinessIndexField> GetRichEntityByLogicalBusinessIndexFieldIdAsync(int? logicalBusinessIndexFieldId);

        /// <summary>
        /// Gets the unique LogicalBusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        DbEntities.LogicalBusinessIndexField GetByModelNameEntityNameIndexNameFieldName(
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
        Task<DbEntities.LogicalBusinessIndexField> GetByModelNameEntityNameIndexNameFieldNameAsync(
            string modelName,
            string entityName,
            string indexName,
            string fieldName);

        /// <summary>
        /// Gets the unique Rich LogicalBusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        DbEntities.LogicalBusinessIndexField GetRichEntityByModelNameEntityNameIndexNameFieldName(
            string modelName,
            string entityName,
            string indexName,
            string fieldName);

        /// <summary>
        /// Gets the unique Rich LogicalBusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        Task<DbEntities.LogicalBusinessIndexField> GetRichEntityByModelNameEntityNameIndexNameFieldNameAsync(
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
        DbEntities.LogicalBusinessIndexField GetByIndexIdFieldId(
            int? indexId,
            int? fieldId);

        /// <summary>
        /// Gets the unique LogicalBusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        Task<DbEntities.LogicalBusinessIndexField> GetByIndexIdFieldIdAsync(
            int? indexId,
            int? fieldId);

        /// <summary>
        /// Gets the unique Rich LogicalBusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        DbEntities.LogicalBusinessIndexField GetRichEntityByIndexIdFieldId(
            int? indexId,
            int? fieldId);

        /// <summary>
        /// Gets the unique Rich LogicalBusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        Task<DbEntities.LogicalBusinessIndexField> GetRichEntityByIndexIdFieldIdAsync(
            int? indexId,
            int? fieldId);

        #endregion
    }
}
