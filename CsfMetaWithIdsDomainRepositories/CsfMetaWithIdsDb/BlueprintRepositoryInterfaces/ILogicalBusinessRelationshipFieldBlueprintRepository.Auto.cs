/****************************
 * ILogicalBusinessRelationshipFieldBlueprintRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using BlueprintModels = CsfMetaWithIds.Blueprint;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="BlueprintModels.LogicalBusinessRelationshipField" /> entity
    /// </summary>
    public partial interface ILogicalBusinessRelationshipFieldBlueprintRepository
        : IReadWriteBlueprintRepository<BlueprintModels.LogicalBusinessRelationshipField>
    {

        #region Methods that find objects

        /// <summary>
        /// Gets the unique LogicalBusinessRelationshipField that is identified by the specified LogicalBusinessRelationshipFieldId
        /// </summary>
        /// <param name="logicalBusinessRelationshipFieldId"></param>
        /// <returns></returns>
        BlueprintModels.LogicalBusinessRelationshipField GetByLogicalBusinessRelationshipFieldId(int logicalBusinessRelationshipFieldId);

        /// <summary>
        /// Gets the unique LogicalBusinessRelationshipField that is identified by the specified LogicalBusinessRelationshipFieldId
        /// </summary>
        /// <param name="logicalBusinessRelationshipFieldId"></param>
        /// <returns></returns>
        Task<BlueprintModels.LogicalBusinessRelationshipField> GetByLogicalBusinessRelationshipFieldIdAsync(int logicalBusinessRelationshipFieldId);

        /// <summary>
        /// Gets the unique LogicalBusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        BlueprintModels.LogicalBusinessRelationshipField GetByModelNameRelationshipNameChildEntityNameChildFieldName(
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
        Task<BlueprintModels.LogicalBusinessRelationshipField> GetByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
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
        BlueprintModels.LogicalBusinessRelationshipField GetByRelationshipIdChildFieldId(
            int relationshipId,
            int childFieldId);

        /// <summary>
        /// Gets the unique LogicalBusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        Task<BlueprintModels.LogicalBusinessRelationshipField> GetByRelationshipIdChildFieldIdAsync(
            int relationshipId,
            int childFieldId);

        #endregion
    }
}
