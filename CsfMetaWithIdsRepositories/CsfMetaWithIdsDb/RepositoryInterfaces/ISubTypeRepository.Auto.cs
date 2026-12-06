/****************************
 * ISubTypeRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="DbEntities.SubType" /> entity
    /// </summary>
    public partial interface ISubTypeRepository
        : ICsfMetaWithIdsDbRepository<DbEntities.SubType>
    {

        #region Methods that return Ids

        /// <summary>
        /// Gets the SubTypeId of the unique SubType that is identified by the specified ModelName, EntityName, SubTypeName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        int GetSubTypeIdByModelNameEntityNameSubTypeName(
            string modelName,
            string entityName,
            string subTypeName);

        /// <summary>
        /// Gets the SubTypeId of the unique SubType that is identified by the specified ModelName, EntityName, SubTypeName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        Task<int> GetSubTypeIdByModelNameEntityNameSubTypeNameAsync(
            string modelName,
            string entityName,
            string subTypeName);

        /// <summary>
        /// Gets the SubTypeId of the unique SubType that is identified by the specified EntityId, SubTypeName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        int GetSubTypeIdByEntityIdSubTypeName(
            int entityId,
            string subTypeName);

        /// <summary>
        /// Gets the SubTypeId of the unique SubType that is identified by the specified EntityId, SubTypeName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        Task<int> GetSubTypeIdByEntityIdSubTypeNameAsync(
            int entityId,
            string subTypeName);

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique SubType that is identified by the specified SubTypeId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <returns></returns>
        DbEntities.SubType GetBySubTypeId(int? subTypeId);

        /// <summary>
        /// Gets the unique SubType that is identified by the specified SubTypeId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <returns></returns>
        Task<DbEntities.SubType> GetBySubTypeIdAsync(int? subTypeId);

        /// <summary>
        /// Gets the unique Rich SubType that is identified by the specified SubTypeId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <returns></returns>
        DbEntities.SubType GetRichEntityBySubTypeId(int? subTypeId);

        /// <summary>
        /// Gets the unique Rich SubType that is identified by the specified SubTypeId
        /// </summary>
        /// <param name="subTypeId"></param>
        /// <returns></returns>
        Task<DbEntities.SubType> GetRichEntityBySubTypeIdAsync(int? subTypeId);

        /// <summary>
        /// Gets the unique SubType that is identified by the specified ModelName, EntityName, SubTypeName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        DbEntities.SubType GetByModelNameEntityNameSubTypeName(
            string modelName,
            string entityName,
            string subTypeName);

        /// <summary>
        /// Gets the unique SubType that is identified by the specified ModelName, EntityName, SubTypeName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        Task<DbEntities.SubType> GetByModelNameEntityNameSubTypeNameAsync(
            string modelName,
            string entityName,
            string subTypeName);

        /// <summary>
        /// Gets the unique Rich SubType that is identified by the specified ModelName, EntityName, SubTypeName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        DbEntities.SubType GetRichEntityByModelNameEntityNameSubTypeName(
            string modelName,
            string entityName,
            string subTypeName);

        /// <summary>
        /// Gets the unique Rich SubType that is identified by the specified ModelName, EntityName, SubTypeName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        Task<DbEntities.SubType> GetRichEntityByModelNameEntityNameSubTypeNameAsync(
            string modelName,
            string entityName,
            string subTypeName);

        /// <summary>
        /// Gets the unique SubType that is identified by the specified EntityId, SubTypeName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        DbEntities.SubType GetByEntityIdSubTypeName(
            int? entityId,
            string subTypeName);

        /// <summary>
        /// Gets the unique SubType that is identified by the specified EntityId, SubTypeName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        Task<DbEntities.SubType> GetByEntityIdSubTypeNameAsync(
            int? entityId,
            string subTypeName);

        /// <summary>
        /// Gets the unique Rich SubType that is identified by the specified EntityId, SubTypeName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        DbEntities.SubType GetRichEntityByEntityIdSubTypeName(
            int? entityId,
            string subTypeName);

        /// <summary>
        /// Gets the unique Rich SubType that is identified by the specified EntityId, SubTypeName
        /// </summary>
        /// <param name="entityId"></param>
        /// <param name="subTypeName"></param>
        /// <returns></returns>
        Task<DbEntities.SubType> GetRichEntityByEntityIdSubTypeNameAsync(
            int? entityId,
            string subTypeName);

        #endregion
    }
}
