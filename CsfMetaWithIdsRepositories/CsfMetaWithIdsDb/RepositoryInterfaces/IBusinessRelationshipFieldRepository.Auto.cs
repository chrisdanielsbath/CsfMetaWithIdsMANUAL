/****************************
 * IBusinessRelationshipFieldRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="DbEntities.BusinessRelationshipField" /> entity
    /// </summary>
    public partial interface IBusinessRelationshipFieldRepository
        : ICsfMetaWithIdsDbRepository<DbEntities.BusinessRelationshipField>
    {

        #region Methods that return Ids

        /// <summary>
        /// Gets the BusinessRelationshipFieldId of the unique BusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        int GetBusinessRelationshipFieldIdByModelNameRelationshipNameChildEntityNameChildFieldName(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName);

        /// <summary>
        /// Gets the BusinessRelationshipFieldId of the unique BusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        Task<int> GetBusinessRelationshipFieldIdByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName);

        /// <summary>
        /// Gets the BusinessRelationshipFieldId of the unique BusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        int GetBusinessRelationshipFieldIdByRelationshipIdChildFieldId(
            int relationshipId,
            int childFieldId);

        /// <summary>
        /// Gets the BusinessRelationshipFieldId of the unique BusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        Task<int> GetBusinessRelationshipFieldIdByRelationshipIdChildFieldIdAsync(
            int relationshipId,
            int childFieldId);

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique BusinessRelationshipField that is identified by the specified BusinessRelationshipFieldId
        /// </summary>
        /// <param name="businessRelationshipFieldId"></param>
        /// <returns></returns>
        DbEntities.BusinessRelationshipField GetByBusinessRelationshipFieldId(int? businessRelationshipFieldId);

        /// <summary>
        /// Gets the unique BusinessRelationshipField that is identified by the specified BusinessRelationshipFieldId
        /// </summary>
        /// <param name="businessRelationshipFieldId"></param>
        /// <returns></returns>
        Task<DbEntities.BusinessRelationshipField> GetByBusinessRelationshipFieldIdAsync(int? businessRelationshipFieldId);

        /// <summary>
        /// Gets the unique Rich BusinessRelationshipField that is identified by the specified BusinessRelationshipFieldId
        /// </summary>
        /// <param name="businessRelationshipFieldId"></param>
        /// <returns></returns>
        DbEntities.BusinessRelationshipField GetRichEntityByBusinessRelationshipFieldId(int? businessRelationshipFieldId);

        /// <summary>
        /// Gets the unique Rich BusinessRelationshipField that is identified by the specified BusinessRelationshipFieldId
        /// </summary>
        /// <param name="businessRelationshipFieldId"></param>
        /// <returns></returns>
        Task<DbEntities.BusinessRelationshipField> GetRichEntityByBusinessRelationshipFieldIdAsync(int? businessRelationshipFieldId);

        /// <summary>
        /// Gets the unique BusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        DbEntities.BusinessRelationshipField GetByModelNameRelationshipNameChildEntityNameChildFieldName(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName);

        /// <summary>
        /// Gets the unique BusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        Task<DbEntities.BusinessRelationshipField> GetByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName);

        /// <summary>
        /// Gets the unique Rich BusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        DbEntities.BusinessRelationshipField GetRichEntityByModelNameRelationshipNameChildEntityNameChildFieldName(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName);

        /// <summary>
        /// Gets the unique Rich BusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        Task<DbEntities.BusinessRelationshipField> GetRichEntityByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName);

        /// <summary>
        /// Gets the unique BusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        DbEntities.BusinessRelationshipField GetByRelationshipIdChildFieldId(
            int? relationshipId,
            int? childFieldId);

        /// <summary>
        /// Gets the unique BusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        Task<DbEntities.BusinessRelationshipField> GetByRelationshipIdChildFieldIdAsync(
            int? relationshipId,
            int? childFieldId);

        /// <summary>
        /// Gets the unique Rich BusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        DbEntities.BusinessRelationshipField GetRichEntityByRelationshipIdChildFieldId(
            int? relationshipId,
            int? childFieldId);

        /// <summary>
        /// Gets the unique Rich BusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        Task<DbEntities.BusinessRelationshipField> GetRichEntityByRelationshipIdChildFieldIdAsync(
            int? relationshipId,
            int? childFieldId);

        #endregion
    }
}
