/****************************
 * ILogicalRelationshipFieldRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="DbEntities.LogicalRelationshipField" /> entity
    /// </summary>
    public partial interface ILogicalRelationshipFieldRepository
        : ICsfMetaWithIdsDbRepository<DbEntities.LogicalRelationshipField>
    {

        #region Methods that return Ids

        /// <summary>
        /// Gets the LogicalRelationshipFieldId of the unique LogicalRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        int GetLogicalRelationshipFieldIdByModelNameRelationshipNameChildEntityNameChildFieldName(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName);

        /// <summary>
        /// Gets the LogicalRelationshipFieldId of the unique LogicalRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        Task<int> GetLogicalRelationshipFieldIdByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName);

        /// <summary>
        /// Gets the LogicalRelationshipFieldId of the unique LogicalRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        int GetLogicalRelationshipFieldIdByRelationshipIdChildFieldId(
            int relationshipId,
            int childFieldId);

        /// <summary>
        /// Gets the LogicalRelationshipFieldId of the unique LogicalRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        Task<int> GetLogicalRelationshipFieldIdByRelationshipIdChildFieldIdAsync(
            int relationshipId,
            int childFieldId);

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique LogicalRelationshipField that is identified by the specified LogicalRelationshipFieldId
        /// </summary>
        /// <param name="logicalRelationshipFieldId"></param>
        /// <returns></returns>
        DbEntities.LogicalRelationshipField GetByLogicalRelationshipFieldId(int? logicalRelationshipFieldId);

        /// <summary>
        /// Gets the unique LogicalRelationshipField that is identified by the specified LogicalRelationshipFieldId
        /// </summary>
        /// <param name="logicalRelationshipFieldId"></param>
        /// <returns></returns>
        Task<DbEntities.LogicalRelationshipField> GetByLogicalRelationshipFieldIdAsync(int? logicalRelationshipFieldId);

        /// <summary>
        /// Gets the unique Rich LogicalRelationshipField that is identified by the specified LogicalRelationshipFieldId
        /// </summary>
        /// <param name="logicalRelationshipFieldId"></param>
        /// <returns></returns>
        DbEntities.LogicalRelationshipField GetRichEntityByLogicalRelationshipFieldId(int? logicalRelationshipFieldId);

        /// <summary>
        /// Gets the unique Rich LogicalRelationshipField that is identified by the specified LogicalRelationshipFieldId
        /// </summary>
        /// <param name="logicalRelationshipFieldId"></param>
        /// <returns></returns>
        Task<DbEntities.LogicalRelationshipField> GetRichEntityByLogicalRelationshipFieldIdAsync(int? logicalRelationshipFieldId);

        /// <summary>
        /// Gets the unique LogicalRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        DbEntities.LogicalRelationshipField GetByModelNameRelationshipNameChildEntityNameChildFieldName(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName);

        /// <summary>
        /// Gets the unique LogicalRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        Task<DbEntities.LogicalRelationshipField> GetByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName);

        /// <summary>
        /// Gets the unique Rich LogicalRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        DbEntities.LogicalRelationshipField GetRichEntityByModelNameRelationshipNameChildEntityNameChildFieldName(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName);

        /// <summary>
        /// Gets the unique Rich LogicalRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        Task<DbEntities.LogicalRelationshipField> GetRichEntityByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName);

        /// <summary>
        /// Gets the unique LogicalRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        DbEntities.LogicalRelationshipField GetByRelationshipIdChildFieldId(
            int? relationshipId,
            int? childFieldId);

        /// <summary>
        /// Gets the unique LogicalRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        Task<DbEntities.LogicalRelationshipField> GetByRelationshipIdChildFieldIdAsync(
            int? relationshipId,
            int? childFieldId);

        /// <summary>
        /// Gets the unique Rich LogicalRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        DbEntities.LogicalRelationshipField GetRichEntityByRelationshipIdChildFieldId(
            int? relationshipId,
            int? childFieldId);

        /// <summary>
        /// Gets the unique Rich LogicalRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        Task<DbEntities.LogicalRelationshipField> GetRichEntityByRelationshipIdChildFieldIdAsync(
            int? relationshipId,
            int? childFieldId);

        #endregion
    }
}
