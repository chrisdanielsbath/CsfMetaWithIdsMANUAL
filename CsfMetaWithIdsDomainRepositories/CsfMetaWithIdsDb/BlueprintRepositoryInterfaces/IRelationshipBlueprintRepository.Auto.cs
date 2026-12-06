/****************************
 * IRelationshipBlueprintRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using BlueprintModels = CsfMetaWithIds.Blueprint;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="BlueprintModels.Relationship" /> entity
    /// </summary>
    public partial interface IRelationshipBlueprintRepository
        : IReadWriteBlueprintRepository<BlueprintModels.Relationship>
    {

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Relationship that is identified by the specified RelationshipId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <returns></returns>
        BlueprintModels.Relationship GetByRelationshipId(int relationshipId);

        /// <summary>
        /// Gets the unique Relationship that is identified by the specified RelationshipId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <returns></returns>
        Task<BlueprintModels.Relationship> GetByRelationshipIdAsync(int relationshipId);

        /// <summary>
        /// Gets the unique Relationship that is identified by the specified ModelName, RelationshipName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        BlueprintModels.Relationship GetByModelNameRelationshipName(
            string modelName,
            string relationshipName);

        /// <summary>
        /// Gets the unique Relationship that is identified by the specified ModelName, RelationshipName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        Task<BlueprintModels.Relationship> GetByModelNameRelationshipNameAsync(
            string modelName,
            string relationshipName);

        /// <summary>
        /// Gets the unique Relationship that is identified by the specified ModelId, RelationshipName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        BlueprintModels.Relationship GetByModelIdRelationshipName(
            int modelId,
            string relationshipName);

        /// <summary>
        /// Gets the unique Relationship that is identified by the specified ModelId, RelationshipName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        Task<BlueprintModels.Relationship> GetByModelIdRelationshipNameAsync(
            int modelId,
            string relationshipName);

        #endregion
    }
}
