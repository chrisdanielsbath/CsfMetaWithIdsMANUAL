/****************************
 * IFieldRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="DbEntities.Field" /> entity
    /// </summary>
    public partial interface IFieldRepository
        : ICsfMetaWithIdsDbRepository<DbEntities.Field>
    {

        #region Methods that return Ids

        /// <summary>
        /// Gets the FieldId of the unique Field that is identified by the specified ModelName, EntityName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        int GetFieldIdByModelNameEntityNameFieldName(
            string modelName,
            string entityName,
            string fieldName);

        /// <summary>
        /// Gets the FieldId of the unique Field that is identified by the specified ModelName, EntityName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        Task<int> GetFieldIdByModelNameEntityNameFieldNameAsync(
            string modelName,
            string entityName,
            string fieldName);

        /// <summary>
        /// Gets the FieldId of the unique Field that is identified by the specified EntityId, FieldName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        int GetFieldIdByEntityIdFieldName(
            int entityId,
            string fieldName);

        /// <summary>
        /// Gets the FieldId of the unique Field that is identified by the specified EntityId, FieldName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        Task<int> GetFieldIdByEntityIdFieldNameAsync(
            int entityId,
            string fieldName);

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Field that is identified by the specified FieldId
        /// </summary>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        DbEntities.Field GetByFieldId(int? fieldId);

        /// <summary>
        /// Gets the unique Field that is identified by the specified FieldId
        /// </summary>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        Task<DbEntities.Field> GetByFieldIdAsync(int? fieldId);

        /// <summary>
        /// Gets the unique Rich Field that is identified by the specified FieldId
        /// </summary>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        DbEntities.Field GetRichEntityByFieldId(int? fieldId);

        /// <summary>
        /// Gets the unique Rich Field that is identified by the specified FieldId
        /// </summary>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        Task<DbEntities.Field> GetRichEntityByFieldIdAsync(int? fieldId);

        /// <summary>
        /// Gets the unique Field that is identified by the specified ModelName, EntityName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        DbEntities.Field GetByModelNameEntityNameFieldName(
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
        Task<DbEntities.Field> GetByModelNameEntityNameFieldNameAsync(
            string modelName,
            string entityName,
            string fieldName);

        /// <summary>
        /// Gets the unique Rich Field that is identified by the specified ModelName, EntityName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        DbEntities.Field GetRichEntityByModelNameEntityNameFieldName(
            string modelName,
            string entityName,
            string fieldName);

        /// <summary>
        /// Gets the unique Rich Field that is identified by the specified ModelName, EntityName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        Task<DbEntities.Field> GetRichEntityByModelNameEntityNameFieldNameAsync(
            string modelName,
            string entityName,
            string fieldName);

        /// <summary>
        /// Gets the unique Field that is identified by the specified EntityId, FieldName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        DbEntities.Field GetByEntityIdFieldName(
            int? entityId,
            string fieldName);

        /// <summary>
        /// Gets the unique Field that is identified by the specified EntityId, FieldName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        Task<DbEntities.Field> GetByEntityIdFieldNameAsync(
            int? entityId,
            string fieldName);

        /// <summary>
        /// Gets the unique Rich Field that is identified by the specified EntityId, FieldName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        DbEntities.Field GetRichEntityByEntityIdFieldName(
            int? entityId,
            string fieldName);

        /// <summary>
        /// Gets the unique Rich Field that is identified by the specified EntityId, FieldName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        Task<DbEntities.Field> GetRichEntityByEntityIdFieldNameAsync(
            int? entityId,
            string fieldName);

        #endregion
    }
}
