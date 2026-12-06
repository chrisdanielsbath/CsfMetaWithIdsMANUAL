/****************************
 * IRelationshipRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="DbEntities.Relationship" /> entity
    /// </summary>
    public partial interface IRelationshipRepository
        : ICsfMetaWithIdsDbRepository<DbEntities.Relationship>
    {

        #region Methods that return Ids

        /// <summary>
        /// Gets the RelationshipId of the unique Relationship that is identified by the specified ModelName, RelationshipName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        int GetRelationshipIdByModelNameRelationshipName(
            string modelName,
            string relationshipName);

        /// <summary>
        /// Gets the RelationshipId of the unique Relationship that is identified by the specified ModelName, RelationshipName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        Task<int> GetRelationshipIdByModelNameRelationshipNameAsync(
            string modelName,
            string relationshipName);

        /// <summary>
        /// Gets the RelationshipId of the unique Relationship that is identified by the specified ModelId, RelationshipName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        int GetRelationshipIdByModelIdRelationshipName(
            int modelId,
            string relationshipName);

        /// <summary>
        /// Gets the RelationshipId of the unique Relationship that is identified by the specified ModelId, RelationshipName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        Task<int> GetRelationshipIdByModelIdRelationshipNameAsync(
            int modelId,
            string relationshipName);

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Relationship that is identified by the specified RelationshipId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <returns></returns>
        DbEntities.Relationship GetByRelationshipId(int? relationshipId);

        /// <summary>
        /// Gets the unique Relationship that is identified by the specified RelationshipId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <returns></returns>
        Task<DbEntities.Relationship> GetByRelationshipIdAsync(int? relationshipId);

        /// <summary>
        /// Gets the unique Rich Relationship that is identified by the specified RelationshipId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <returns></returns>
        DbEntities.Relationship GetRichEntityByRelationshipId(int? relationshipId);

        /// <summary>
        /// Gets the unique Rich Relationship that is identified by the specified RelationshipId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <returns></returns>
        Task<DbEntities.Relationship> GetRichEntityByRelationshipIdAsync(int? relationshipId);

        /// <summary>
        /// Gets the unique Relationship that is identified by the specified ModelName, RelationshipName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        DbEntities.Relationship GetByModelNameRelationshipName(
            string modelName,
            string relationshipName);

        /// <summary>
        /// Gets the unique Relationship that is identified by the specified ModelName, RelationshipName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        Task<DbEntities.Relationship> GetByModelNameRelationshipNameAsync(
            string modelName,
            string relationshipName);

        /// <summary>
        /// Gets the unique Rich Relationship that is identified by the specified ModelName, RelationshipName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        DbEntities.Relationship GetRichEntityByModelNameRelationshipName(
            string modelName,
            string relationshipName);

        /// <summary>
        /// Gets the unique Rich Relationship that is identified by the specified ModelName, RelationshipName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        Task<DbEntities.Relationship> GetRichEntityByModelNameRelationshipNameAsync(
            string modelName,
            string relationshipName);

        /// <summary>
        /// Gets the unique Relationship that is identified by the specified ModelId, RelationshipName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        DbEntities.Relationship GetByModelIdRelationshipName(
            int? modelId,
            string relationshipName);

        /// <summary>
        /// Gets the unique Relationship that is identified by the specified ModelId, RelationshipName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        Task<DbEntities.Relationship> GetByModelIdRelationshipNameAsync(
            int? modelId,
            string relationshipName);

        /// <summary>
        /// Gets the unique Rich Relationship that is identified by the specified ModelId, RelationshipName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        DbEntities.Relationship GetRichEntityByModelIdRelationshipName(
            int? modelId,
            string relationshipName);

        /// <summary>
        /// Gets the unique Rich Relationship that is identified by the specified ModelId, RelationshipName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        Task<DbEntities.Relationship> GetRichEntityByModelIdRelationshipNameAsync(
            int? modelId,
            string relationshipName);

        #endregion
    }
}
