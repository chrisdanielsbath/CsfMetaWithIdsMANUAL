/****************************
 * IFieldFamilyRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="DbEntities.FieldFamily" /> entity
    /// </summary>
    public partial interface IFieldFamilyRepository
        : ICsfMetaWithIdsDbRepository<DbEntities.FieldFamily>
    {

        #region Methods that return Ids

        /// <summary>
        /// Gets the FieldFamilyId of the unique FieldFamily that is identified by the specified ModelName, EntityName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        int GetFieldFamilyIdByModelNameEntityNameFieldFamilyName(
            string modelName,
            string entityName,
            string fieldFamilyName);

        /// <summary>
        /// Gets the FieldFamilyId of the unique FieldFamily that is identified by the specified ModelName, EntityName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        Task<int> GetFieldFamilyIdByModelNameEntityNameFieldFamilyNameAsync(
            string modelName,
            string entityName,
            string fieldFamilyName);

        /// <summary>
        /// Gets the FieldFamilyId of the unique FieldFamily that is identified by the specified EntityId, FieldFamilyName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        int GetFieldFamilyIdByEntityIdFieldFamilyName(
            int entityId,
            string fieldFamilyName);

        /// <summary>
        /// Gets the FieldFamilyId of the unique FieldFamily that is identified by the specified EntityId, FieldFamilyName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        Task<int> GetFieldFamilyIdByEntityIdFieldFamilyNameAsync(
            int entityId,
            string fieldFamilyName);

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique FieldFamily that is identified by the specified FieldFamilyId
        /// </summary>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        DbEntities.FieldFamily GetByFieldFamilyId(int? fieldFamilyId);

        /// <summary>
        /// Gets the unique FieldFamily that is identified by the specified FieldFamilyId
        /// </summary>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        Task<DbEntities.FieldFamily> GetByFieldFamilyIdAsync(int? fieldFamilyId);

        /// <summary>
        /// Gets the unique Rich FieldFamily that is identified by the specified FieldFamilyId
        /// </summary>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        DbEntities.FieldFamily GetRichEntityByFieldFamilyId(int? fieldFamilyId);

        /// <summary>
        /// Gets the unique Rich FieldFamily that is identified by the specified FieldFamilyId
        /// </summary>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        Task<DbEntities.FieldFamily> GetRichEntityByFieldFamilyIdAsync(int? fieldFamilyId);

        /// <summary>
        /// Gets the unique FieldFamily that is identified by the specified ModelName, EntityName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        DbEntities.FieldFamily GetByModelNameEntityNameFieldFamilyName(
            string modelName,
            string entityName,
            string fieldFamilyName);

        /// <summary>
        /// Gets the unique FieldFamily that is identified by the specified ModelName, EntityName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        Task<DbEntities.FieldFamily> GetByModelNameEntityNameFieldFamilyNameAsync(
            string modelName,
            string entityName,
            string fieldFamilyName);

        /// <summary>
        /// Gets the unique Rich FieldFamily that is identified by the specified ModelName, EntityName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        DbEntities.FieldFamily GetRichEntityByModelNameEntityNameFieldFamilyName(
            string modelName,
            string entityName,
            string fieldFamilyName);

        /// <summary>
        /// Gets the unique Rich FieldFamily that is identified by the specified ModelName, EntityName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        Task<DbEntities.FieldFamily> GetRichEntityByModelNameEntityNameFieldFamilyNameAsync(
            string modelName,
            string entityName,
            string fieldFamilyName);

        /// <summary>
        /// Gets the unique FieldFamily that is identified by the specified EntityId, FieldFamilyName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        DbEntities.FieldFamily GetByEntityIdFieldFamilyName(
            int? entityId,
            string fieldFamilyName);

        /// <summary>
        /// Gets the unique FieldFamily that is identified by the specified EntityId, FieldFamilyName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        Task<DbEntities.FieldFamily> GetByEntityIdFieldFamilyNameAsync(
            int? entityId,
            string fieldFamilyName);

        /// <summary>
        /// Gets the unique Rich FieldFamily that is identified by the specified EntityId, FieldFamilyName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        DbEntities.FieldFamily GetRichEntityByEntityIdFieldFamilyName(
            int? entityId,
            string fieldFamilyName);

        /// <summary>
        /// Gets the unique Rich FieldFamily that is identified by the specified EntityId, FieldFamilyName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        Task<DbEntities.FieldFamily> GetRichEntityByEntityIdFieldFamilyNameAsync(
            int? entityId,
            string fieldFamilyName);

        #endregion
    }
}
