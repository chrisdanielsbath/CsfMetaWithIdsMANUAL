/****************************
 * ISubTypeFieldFamilyRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="DbEntities.SubTypeFieldFamily" /> entity
    /// </summary>
    public partial interface ISubTypeFieldFamilyRepository
        : ICsfMetaWithIdsDbRepository<DbEntities.SubTypeFieldFamily>
    {

        #region Methods that return Ids

        /// <summary>
        /// Gets the SubTypeFieldFamilyId of the unique SubTypeFieldFamily that is identified by the specified ModelName, EntityName, SubTypeName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        int GetSubTypeFieldFamilyIdByModelNameEntityNameSubTypeNameFieldFamilyName(
            string modelName,
            string entityName,
            string subTypeName,
            string fieldFamilyName);

        /// <summary>
        /// Gets the SubTypeFieldFamilyId of the unique SubTypeFieldFamily that is identified by the specified ModelName, EntityName, SubTypeName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        Task<int> GetSubTypeFieldFamilyIdByModelNameEntityNameSubTypeNameFieldFamilyNameAsync(
            string modelName,
            string entityName,
            string subTypeName,
            string fieldFamilyName);

        /// <summary>
        /// Gets the SubTypeFieldFamilyId of the unique SubTypeFieldFamily that is identified by the specified SubTypeId, FieldFamilyId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        int GetSubTypeFieldFamilyIdBySubTypeIdFieldFamilyId(
            int subTypeId,
            int fieldFamilyId);

        /// <summary>
        /// Gets the SubTypeFieldFamilyId of the unique SubTypeFieldFamily that is identified by the specified SubTypeId, FieldFamilyId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        Task<int> GetSubTypeFieldFamilyIdBySubTypeIdFieldFamilyIdAsync(
            int subTypeId,
            int fieldFamilyId);

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique SubTypeFieldFamily that is identified by the specified SubTypeFieldFamilyId
        /// </summary>
        /// <param name="subTypeFieldFamilyId"></param>
        /// <returns></returns>
        DbEntities.SubTypeFieldFamily GetBySubTypeFieldFamilyId(int? subTypeFieldFamilyId);

        /// <summary>
        /// Gets the unique SubTypeFieldFamily that is identified by the specified SubTypeFieldFamilyId
        /// </summary>
        /// <param name="subTypeFieldFamilyId"></param>
        /// <returns></returns>
        Task<DbEntities.SubTypeFieldFamily> GetBySubTypeFieldFamilyIdAsync(int? subTypeFieldFamilyId);

        /// <summary>
        /// Gets the unique Rich SubTypeFieldFamily that is identified by the specified SubTypeFieldFamilyId
        /// </summary>
        /// <param name="subTypeFieldFamilyId"></param>
        /// <returns></returns>
        DbEntities.SubTypeFieldFamily GetRichEntityBySubTypeFieldFamilyId(int? subTypeFieldFamilyId);

        /// <summary>
        /// Gets the unique Rich SubTypeFieldFamily that is identified by the specified SubTypeFieldFamilyId
        /// </summary>
        /// <param name="subTypeFieldFamilyId"></param>
        /// <returns></returns>
        Task<DbEntities.SubTypeFieldFamily> GetRichEntityBySubTypeFieldFamilyIdAsync(int? subTypeFieldFamilyId);

        /// <summary>
        /// Gets the unique SubTypeFieldFamily that is identified by the specified ModelName, EntityName, SubTypeName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        DbEntities.SubTypeFieldFamily GetByModelNameEntityNameSubTypeNameFieldFamilyName(
            string modelName,
            string entityName,
            string subTypeName,
            string fieldFamilyName);

        /// <summary>
        /// Gets the unique SubTypeFieldFamily that is identified by the specified ModelName, EntityName, SubTypeName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        Task<DbEntities.SubTypeFieldFamily> GetByModelNameEntityNameSubTypeNameFieldFamilyNameAsync(
            string modelName,
            string entityName,
            string subTypeName,
            string fieldFamilyName);

        /// <summary>
        /// Gets the unique Rich SubTypeFieldFamily that is identified by the specified ModelName, EntityName, SubTypeName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        DbEntities.SubTypeFieldFamily GetRichEntityByModelNameEntityNameSubTypeNameFieldFamilyName(
            string modelName,
            string entityName,
            string subTypeName,
            string fieldFamilyName);

        /// <summary>
        /// Gets the unique Rich SubTypeFieldFamily that is identified by the specified ModelName, EntityName, SubTypeName, FieldFamilyName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        Task<DbEntities.SubTypeFieldFamily> GetRichEntityByModelNameEntityNameSubTypeNameFieldFamilyNameAsync(
            string modelName,
            string entityName,
            string subTypeName,
            string fieldFamilyName);

        /// <summary>
        /// Gets the unique SubTypeFieldFamily that is identified by the specified SubTypeId, FieldFamilyId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        DbEntities.SubTypeFieldFamily GetBySubTypeIdFieldFamilyId(
            int? subTypeId,
            int? fieldFamilyId);

        /// <summary>
        /// Gets the unique SubTypeFieldFamily that is identified by the specified SubTypeId, FieldFamilyId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        Task<DbEntities.SubTypeFieldFamily> GetBySubTypeIdFieldFamilyIdAsync(
            int? subTypeId,
            int? fieldFamilyId);

        /// <summary>
        /// Gets the unique Rich SubTypeFieldFamily that is identified by the specified SubTypeId, FieldFamilyId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        DbEntities.SubTypeFieldFamily GetRichEntityBySubTypeIdFieldFamilyId(
            int? subTypeId,
            int? fieldFamilyId);

        /// <summary>
        /// Gets the unique Rich SubTypeFieldFamily that is identified by the specified SubTypeId, FieldFamilyId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <param name="fieldFamilyId"></param>
        /// <returns></returns>
        Task<DbEntities.SubTypeFieldFamily> GetRichEntityBySubTypeIdFieldFamilyIdAsync(
            int? subTypeId,
            int? fieldFamilyId);

        #endregion
    }
}
