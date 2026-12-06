/****************************
 * IDomainRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="DbEntities.Domain" /> entity
    /// </summary>
    public partial interface IDomainRepository
        : ICsfMetaWithIdsDbRepository<DbEntities.Domain>
    {

        #region Methods that return Ids

        /// <summary>
        /// Gets the DomainId of the unique Domain that is identified by the specified ModelName, DomainName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        int GetDomainIdByModelNameDomainName(
            string modelName,
            string domainName);

        /// <summary>
        /// Gets the DomainId of the unique Domain that is identified by the specified ModelName, DomainName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        Task<int> GetDomainIdByModelNameDomainNameAsync(
            string modelName,
            string domainName);

        /// <summary>
        /// Gets the DomainId of the unique Domain that is identified by the specified ModelId, DomainName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        int GetDomainIdByModelIdDomainName(
            int modelId,
            string domainName);

        /// <summary>
        /// Gets the DomainId of the unique Domain that is identified by the specified ModelId, DomainName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        Task<int> GetDomainIdByModelIdDomainNameAsync(
            int modelId,
            string domainName);

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Domain that is identified by the specified DomainId
        /// </summary>
        /// <param name="domainId"></param>
        /// <returns></returns>
        DbEntities.Domain GetByDomainId(int? domainId);

        /// <summary>
        /// Gets the unique Domain that is identified by the specified DomainId
        /// </summary>
        /// <param name="domainId"></param>
        /// <returns></returns>
        Task<DbEntities.Domain> GetByDomainIdAsync(int? domainId);

        /// <summary>
        /// Gets the unique Rich Domain that is identified by the specified DomainId
        /// </summary>
        /// <param name="domainId"></param>
        /// <returns></returns>
        DbEntities.Domain GetRichEntityByDomainId(int? domainId);

        /// <summary>
        /// Gets the unique Rich Domain that is identified by the specified DomainId
        /// </summary>
        /// <param name="domainId"></param>
        /// <returns></returns>
        Task<DbEntities.Domain> GetRichEntityByDomainIdAsync(int? domainId);

        /// <summary>
        /// Gets the unique Domain that is identified by the specified ModelName, DomainName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        DbEntities.Domain GetByModelNameDomainName(
            string modelName,
            string domainName);

        /// <summary>
        /// Gets the unique Domain that is identified by the specified ModelName, DomainName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        Task<DbEntities.Domain> GetByModelNameDomainNameAsync(
            string modelName,
            string domainName);

        /// <summary>
        /// Gets the unique Rich Domain that is identified by the specified ModelName, DomainName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        DbEntities.Domain GetRichEntityByModelNameDomainName(
            string modelName,
            string domainName);

        /// <summary>
        /// Gets the unique Rich Domain that is identified by the specified ModelName, DomainName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        Task<DbEntities.Domain> GetRichEntityByModelNameDomainNameAsync(
            string modelName,
            string domainName);

        /// <summary>
        /// Gets the unique Domain that is identified by the specified ModelId, DomainName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        DbEntities.Domain GetByModelIdDomainName(
            int? modelId,
            string domainName);

        /// <summary>
        /// Gets the unique Domain that is identified by the specified ModelId, DomainName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        Task<DbEntities.Domain> GetByModelIdDomainNameAsync(
            int? modelId,
            string domainName);

        /// <summary>
        /// Gets the unique Rich Domain that is identified by the specified ModelId, DomainName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        DbEntities.Domain GetRichEntityByModelIdDomainName(
            int? modelId,
            string domainName);

        /// <summary>
        /// Gets the unique Rich Domain that is identified by the specified ModelId, DomainName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        Task<DbEntities.Domain> GetRichEntityByModelIdDomainNameAsync(
            int? modelId,
            string domainName);

        #endregion
    }
}
