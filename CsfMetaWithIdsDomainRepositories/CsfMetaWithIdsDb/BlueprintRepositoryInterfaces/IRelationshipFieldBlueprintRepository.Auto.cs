/****************************
 * IRelationshipFieldBlueprintRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using BlueprintModels = CsfMetaWithIds.Blueprint;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="BlueprintModels.RelationshipField" /> entity
    /// </summary>
    public partial interface IRelationshipFieldBlueprintRepository
        : IReadWriteBlueprintRepository<BlueprintModels.RelationshipField>
    {

        #region Methods that find objects

        /// <summary>
        /// Gets the unique RelationshipField that is identified by the specified RelationshipFieldId
        /// </summary>
        /// <param name="relationshipFieldId"></param>
        /// <returns></returns>
        BlueprintModels.RelationshipField GetByRelationshipFieldId(int relationshipFieldId);

        /// <summary>
        /// Gets the unique RelationshipField that is identified by the specified RelationshipFieldId
        /// </summary>
        /// <param name="relationshipFieldId"></param>
        /// <returns></returns>
        Task<BlueprintModels.RelationshipField> GetByRelationshipFieldIdAsync(int relationshipFieldId);

        /// <summary>
        /// Gets the unique RelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        BlueprintModels.RelationshipField GetByModelNameRelationshipNameChildEntityNameChildFieldName(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName);

        /// <summary>
        /// Gets the unique RelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        Task<BlueprintModels.RelationshipField> GetByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName);

        /// <summary>
        /// Gets the unique RelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        BlueprintModels.RelationshipField GetByRelationshipIdChildFieldId(
            int relationshipId,
            int childFieldId);

        /// <summary>
        /// Gets the unique RelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        Task<BlueprintModels.RelationshipField> GetByRelationshipIdChildFieldIdAsync(
            int relationshipId,
            int childFieldId);

        #endregion
    }
}
