/****************************
 * ILogicalRelationshipFieldBlueprintRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using BlueprintModels = CsfMetaWithIds.Blueprint;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="BlueprintModels.LogicalRelationshipField" /> entity
    /// </summary>
    public partial interface ILogicalRelationshipFieldBlueprintRepository
        : IReadWriteBlueprintRepository<BlueprintModels.LogicalRelationshipField>
    {

        #region Methods that find objects

        /// <summary>
        /// Gets the unique LogicalRelationshipField that is identified by the specified LogicalRelationshipFieldId
        /// </summary>
        /// <param name="logicalRelationshipFieldId"></param>
        /// <returns></returns>
        BlueprintModels.LogicalRelationshipField GetByLogicalRelationshipFieldId(int logicalRelationshipFieldId);

        /// <summary>
        /// Gets the unique LogicalRelationshipField that is identified by the specified LogicalRelationshipFieldId
        /// </summary>
        /// <param name="logicalRelationshipFieldId"></param>
        /// <returns></returns>
        Task<BlueprintModels.LogicalRelationshipField> GetByLogicalRelationshipFieldIdAsync(int logicalRelationshipFieldId);

        /// <summary>
        /// Gets the unique LogicalRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        BlueprintModels.LogicalRelationshipField GetByModelNameRelationshipNameChildEntityNameChildFieldName(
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
        Task<BlueprintModels.LogicalRelationshipField> GetByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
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
        BlueprintModels.LogicalRelationshipField GetByRelationshipIdChildFieldId(
            int relationshipId,
            int childFieldId);

        /// <summary>
        /// Gets the unique LogicalRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        Task<BlueprintModels.LogicalRelationshipField> GetByRelationshipIdChildFieldIdAsync(
            int relationshipId,
            int childFieldId);

        #endregion
    }
}
