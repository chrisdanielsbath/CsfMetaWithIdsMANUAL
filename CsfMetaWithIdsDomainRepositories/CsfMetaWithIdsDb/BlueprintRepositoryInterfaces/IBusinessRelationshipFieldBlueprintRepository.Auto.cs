/****************************
 * IBusinessRelationshipFieldBlueprintRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using BlueprintModels = CsfMetaWithIds.Blueprint;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="BlueprintModels.BusinessRelationshipField" /> entity
    /// </summary>
    public partial interface IBusinessRelationshipFieldBlueprintRepository
        : IReadWriteBlueprintRepository<BlueprintModels.BusinessRelationshipField>
    {

        #region Methods that find objects

        /// <summary>
        /// Gets the unique BusinessRelationshipField that is identified by the specified BusinessRelationshipFieldId
        /// </summary>
        /// <param name="businessRelationshipFieldId"></param>
        /// <returns></returns>
        BlueprintModels.BusinessRelationshipField GetByBusinessRelationshipFieldId(int businessRelationshipFieldId);

        /// <summary>
        /// Gets the unique BusinessRelationshipField that is identified by the specified BusinessRelationshipFieldId
        /// </summary>
        /// <param name="businessRelationshipFieldId"></param>
        /// <returns></returns>
        Task<BlueprintModels.BusinessRelationshipField> GetByBusinessRelationshipFieldIdAsync(int businessRelationshipFieldId);

        /// <summary>
        /// Gets the unique BusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        BlueprintModels.BusinessRelationshipField GetByModelNameRelationshipNameChildEntityNameChildFieldName(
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
        Task<BlueprintModels.BusinessRelationshipField> GetByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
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
        BlueprintModels.BusinessRelationshipField GetByRelationshipIdChildFieldId(
            int relationshipId,
            int childFieldId);

        /// <summary>
        /// Gets the unique BusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        Task<BlueprintModels.BusinessRelationshipField> GetByRelationshipIdChildFieldIdAsync(
            int relationshipId,
            int childFieldId);

        #endregion
    }
}
