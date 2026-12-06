/****************************
 * IRelationshipFieldRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="DbEntities.RelationshipField" /> entity
    /// </summary>
    public partial interface IRelationshipFieldRepository
        : ICsfMetaWithIdsDbRepository<DbEntities.RelationshipField>
    {

        #region Methods that return Ids

        /// <summary>
        /// Gets the RelationshipFieldId of the unique RelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        int GetRelationshipFieldIdByModelNameRelationshipNameChildEntityNameChildFieldName(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName);

        /// <summary>
        /// Gets the RelationshipFieldId of the unique RelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        Task<int> GetRelationshipFieldIdByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName);

        /// <summary>
        /// Gets the RelationshipFieldId of the unique RelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        int GetRelationshipFieldIdByRelationshipIdChildFieldId(
            int relationshipId,
            int childFieldId);

        /// <summary>
        /// Gets the RelationshipFieldId of the unique RelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        Task<int> GetRelationshipFieldIdByRelationshipIdChildFieldIdAsync(
            int relationshipId,
            int childFieldId);

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique RelationshipField that is identified by the specified RelationshipFieldId
        /// </summary>
        /// <param name="relationshipFieldId"></param>
        /// <returns></returns>
        DbEntities.RelationshipField GetByRelationshipFieldId(int? relationshipFieldId);

        /// <summary>
        /// Gets the unique RelationshipField that is identified by the specified RelationshipFieldId
        /// </summary>
        /// <param name="relationshipFieldId"></param>
        /// <returns></returns>
        Task<DbEntities.RelationshipField> GetByRelationshipFieldIdAsync(int? relationshipFieldId);

        /// <summary>
        /// Gets the unique Rich RelationshipField that is identified by the specified RelationshipFieldId
        /// </summary>
        /// <param name="relationshipFieldId"></param>
        /// <returns></returns>
        DbEntities.RelationshipField GetRichEntityByRelationshipFieldId(int? relationshipFieldId);

        /// <summary>
        /// Gets the unique Rich RelationshipField that is identified by the specified RelationshipFieldId
        /// </summary>
        /// <param name="relationshipFieldId"></param>
        /// <returns></returns>
        Task<DbEntities.RelationshipField> GetRichEntityByRelationshipFieldIdAsync(int? relationshipFieldId);

        /// <summary>
        /// Gets the unique RelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        DbEntities.RelationshipField GetByModelNameRelationshipNameChildEntityNameChildFieldName(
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
        Task<DbEntities.RelationshipField> GetByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName);

        /// <summary>
        /// Gets the unique Rich RelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        DbEntities.RelationshipField GetRichEntityByModelNameRelationshipNameChildEntityNameChildFieldName(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName);

        /// <summary>
        /// Gets the unique Rich RelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        Task<DbEntities.RelationshipField> GetRichEntityByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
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
        DbEntities.RelationshipField GetByRelationshipIdChildFieldId(
            int? relationshipId,
            int? childFieldId);

        /// <summary>
        /// Gets the unique RelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        Task<DbEntities.RelationshipField> GetByRelationshipIdChildFieldIdAsync(
            int? relationshipId,
            int? childFieldId);

        /// <summary>
        /// Gets the unique Rich RelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        DbEntities.RelationshipField GetRichEntityByRelationshipIdChildFieldId(
            int? relationshipId,
            int? childFieldId);

        /// <summary>
        /// Gets the unique Rich RelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        Task<DbEntities.RelationshipField> GetRichEntityByRelationshipIdChildFieldIdAsync(
            int? relationshipId,
            int? childFieldId);

        #endregion
    }
}
