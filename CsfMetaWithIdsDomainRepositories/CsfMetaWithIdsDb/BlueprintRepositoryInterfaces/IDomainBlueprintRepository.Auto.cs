/****************************
 * IDomainBlueprintRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using BlueprintModels = CsfMetaWithIds.Blueprint;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="BlueprintModels.Domain" /> entity
    /// </summary>
    public partial interface IDomainBlueprintRepository
        : IReadWriteBlueprintRepository<BlueprintModels.Domain>
    {

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Domain that is identified by the specified DomainId
        /// </summary>
        /// <param name="domainId"></param>
        /// <returns></returns>
        BlueprintModels.Domain GetByDomainId(int domainId);

        /// <summary>
        /// Gets the unique Domain that is identified by the specified DomainId
        /// </summary>
        /// <param name="domainId"></param>
        /// <returns></returns>
        Task<BlueprintModels.Domain> GetByDomainIdAsync(int domainId);

        /// <summary>
        /// Gets the unique Domain that is identified by the specified ModelName, DomainName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        BlueprintModels.Domain GetByModelNameDomainName(
            string modelName,
            string domainName);

        /// <summary>
        /// Gets the unique Domain that is identified by the specified ModelName, DomainName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        Task<BlueprintModels.Domain> GetByModelNameDomainNameAsync(
            string modelName,
            string domainName);

        /// <summary>
        /// Gets the unique Domain that is identified by the specified ModelId, DomainName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        BlueprintModels.Domain GetByModelIdDomainName(
            int modelId,
            string domainName);

        /// <summary>
        /// Gets the unique Domain that is identified by the specified ModelId, DomainName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="domainName"></param>
        /// <returns></returns>
        Task<BlueprintModels.Domain> GetByModelIdDomainNameAsync(
            int modelId,
            string domainName);

        #endregion
    }
}
