/****************************
 * ILogicalBusinessRelationshipFieldRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="DbEntities.LogicalBusinessRelationshipField" /> entity
    /// </summary>
    public partial interface ILogicalBusinessRelationshipFieldRepository
        : ICsfMetaWithIdsDbRepository<DbEntities.LogicalBusinessRelationshipField>
    {

        #region Methods that return Ids

        /// <summary>
        /// Gets the LogicalBusinessRelationshipFieldId of the unique LogicalBusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        int GetLogicalBusinessRelationshipFieldIdByModelNameRelationshipNameChildEntityNameChildFieldName(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName);

        /// <summary>
        /// Gets the LogicalBusinessRelationshipFieldId of the unique LogicalBusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        Task<int> GetLogicalBusinessRelationshipFieldIdByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName);

        /// <summary>
        /// Gets the LogicalBusinessRelationshipFieldId of the unique LogicalBusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        int GetLogicalBusinessRelationshipFieldIdByRelationshipIdChildFieldId(
            int relationshipId,
            int childFieldId);

        /// <summary>
        /// Gets the LogicalBusinessRelationshipFieldId of the unique LogicalBusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        Task<int> GetLogicalBusinessRelationshipFieldIdByRelationshipIdChildFieldIdAsync(
            int relationshipId,
            int childFieldId);

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique LogicalBusinessRelationshipField that is identified by the specified LogicalBusinessRelationshipFieldId
        /// </summary>
        /// <param name="logicalBusinessRelationshipFieldId"></param>
        /// <returns></returns>
        DbEntities.LogicalBusinessRelationshipField GetByLogicalBusinessRelationshipFieldId(int? logicalBusinessRelationshipFieldId);

        /// <summary>
        /// Gets the unique LogicalBusinessRelationshipField that is identified by the specified LogicalBusinessRelationshipFieldId
        /// </summary>
        /// <param name="logicalBusinessRelationshipFieldId"></param>
        /// <returns></returns>
        Task<DbEntities.LogicalBusinessRelationshipField> GetByLogicalBusinessRelationshipFieldIdAsync(int? logicalBusinessRelationshipFieldId);

        /// <summary>
        /// Gets the unique Rich LogicalBusinessRelationshipField that is identified by the specified LogicalBusinessRelationshipFieldId
        /// </summary>
        /// <param name="logicalBusinessRelationshipFieldId"></param>
        /// <returns></returns>
        DbEntities.LogicalBusinessRelationshipField GetRichEntityByLogicalBusinessRelationshipFieldId(int? logicalBusinessRelationshipFieldId);

        /// <summary>
        /// Gets the unique Rich LogicalBusinessRelationshipField that is identified by the specified LogicalBusinessRelationshipFieldId
        /// </summary>
        /// <param name="logicalBusinessRelationshipFieldId"></param>
        /// <returns></returns>
        Task<DbEntities.LogicalBusinessRelationshipField> GetRichEntityByLogicalBusinessRelationshipFieldIdAsync(int? logicalBusinessRelationshipFieldId);

        /// <summary>
        /// Gets the unique LogicalBusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        DbEntities.LogicalBusinessRelationshipField GetByModelNameRelationshipNameChildEntityNameChildFieldName(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName);

        /// <summary>
        /// Gets the unique LogicalBusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        Task<DbEntities.LogicalBusinessRelationshipField> GetByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName);

        /// <summary>
        /// Gets the unique Rich LogicalBusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        DbEntities.LogicalBusinessRelationshipField GetRichEntityByModelNameRelationshipNameChildEntityNameChildFieldName(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName);

        /// <summary>
        /// Gets the unique Rich LogicalBusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        Task<DbEntities.LogicalBusinessRelationshipField> GetRichEntityByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName);

        /// <summary>
        /// Gets the unique LogicalBusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        DbEntities.LogicalBusinessRelationshipField GetByRelationshipIdChildFieldId(
            int? relationshipId,
            int? childFieldId);

        /// <summary>
        /// Gets the unique LogicalBusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        Task<DbEntities.LogicalBusinessRelationshipField> GetByRelationshipIdChildFieldIdAsync(
            int? relationshipId,
            int? childFieldId);

        /// <summary>
        /// Gets the unique Rich LogicalBusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        DbEntities.LogicalBusinessRelationshipField GetRichEntityByRelationshipIdChildFieldId(
            int? relationshipId,
            int? childFieldId);

        /// <summary>
        /// Gets the unique Rich LogicalBusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        Task<DbEntities.LogicalBusinessRelationshipField> GetRichEntityByRelationshipIdChildFieldIdAsync(
            int? relationshipId,
            int? childFieldId);

        #endregion
    }
}
