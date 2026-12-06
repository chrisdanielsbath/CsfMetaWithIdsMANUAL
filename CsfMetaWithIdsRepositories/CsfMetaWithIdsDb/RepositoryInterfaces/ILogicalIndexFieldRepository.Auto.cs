/****************************
 * ILogicalIndexFieldRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="DbEntities.LogicalIndexField" /> entity
    /// </summary>
    public partial interface ILogicalIndexFieldRepository
        : ICsfMetaWithIdsDbRepository<DbEntities.LogicalIndexField>
    {

        #region Methods that return Ids

        /// <summary>
        /// Gets the LogicalIndexFieldId of the unique LogicalIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        int GetLogicalIndexFieldIdByModelNameEntityNameIndexNameFieldName(
            string modelName,
            string entityName,
            string indexName,
            string fieldName);

        /// <summary>
        /// Gets the LogicalIndexFieldId of the unique LogicalIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        Task<int> GetLogicalIndexFieldIdByModelNameEntityNameIndexNameFieldNameAsync(
            string modelName,
            string entityName,
            string indexName,
            string fieldName);

        /// <summary>
        /// Gets the LogicalIndexFieldId of the unique LogicalIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        int GetLogicalIndexFieldIdByIndexIdFieldId(
            int indexId,
            int fieldId);

        /// <summary>
        /// Gets the LogicalIndexFieldId of the unique LogicalIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        Task<int> GetLogicalIndexFieldIdByIndexIdFieldIdAsync(
            int indexId,
            int fieldId);

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique LogicalIndexField that is identified by the specified LogicalIndexFieldId
        /// </summary>
        /// <param name="logicalIndexFieldId"></param>
        /// <returns></returns>
        DbEntities.LogicalIndexField GetByLogicalIndexFieldId(int? logicalIndexFieldId);

        /// <summary>
        /// Gets the unique LogicalIndexField that is identified by the specified LogicalIndexFieldId
        /// </summary>
        /// <param name="logicalIndexFieldId"></param>
        /// <returns></returns>
        Task<DbEntities.LogicalIndexField> GetByLogicalIndexFieldIdAsync(int? logicalIndexFieldId);

        /// <summary>
        /// Gets the unique Rich LogicalIndexField that is identified by the specified LogicalIndexFieldId
        /// </summary>
        /// <param name="logicalIndexFieldId"></param>
        /// <returns></returns>
        DbEntities.LogicalIndexField GetRichEntityByLogicalIndexFieldId(int? logicalIndexFieldId);

        /// <summary>
        /// Gets the unique Rich LogicalIndexField that is identified by the specified LogicalIndexFieldId
        /// </summary>
        /// <param name="logicalIndexFieldId"></param>
        /// <returns></returns>
        Task<DbEntities.LogicalIndexField> GetRichEntityByLogicalIndexFieldIdAsync(int? logicalIndexFieldId);

        /// <summary>
        /// Gets the unique LogicalIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        DbEntities.LogicalIndexField GetByModelNameEntityNameIndexNameFieldName(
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
        Task<DbEntities.LogicalIndexField> GetByModelNameEntityNameIndexNameFieldNameAsync(
            string modelName,
            string entityName,
            string indexName,
            string fieldName);

        /// <summary>
        /// Gets the unique Rich LogicalIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        DbEntities.LogicalIndexField GetRichEntityByModelNameEntityNameIndexNameFieldName(
            string modelName,
            string entityName,
            string indexName,
            string fieldName);

        /// <summary>
        /// Gets the unique Rich LogicalIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        Task<DbEntities.LogicalIndexField> GetRichEntityByModelNameEntityNameIndexNameFieldNameAsync(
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
        DbEntities.LogicalIndexField GetByIndexIdFieldId(
            int? indexId,
            int? fieldId);

        /// <summary>
        /// Gets the unique LogicalIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        Task<DbEntities.LogicalIndexField> GetByIndexIdFieldIdAsync(
            int? indexId,
            int? fieldId);

        /// <summary>
        /// Gets the unique Rich LogicalIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        DbEntities.LogicalIndexField GetRichEntityByIndexIdFieldId(
            int? indexId,
            int? fieldId);

        /// <summary>
        /// Gets the unique Rich LogicalIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        Task<DbEntities.LogicalIndexField> GetRichEntityByIndexIdFieldIdAsync(
            int? indexId,
            int? fieldId);

        #endregion
    }
}
