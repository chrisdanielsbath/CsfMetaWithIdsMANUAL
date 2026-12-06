/****************************
 * IModelDomainRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using DomainModels = CsfMetaWithIds.Domain;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.DomainRepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="DomainModels.Model" /> entity
    /// </summary>
    public partial interface IModelDomainRepository
        : IReadWriteDomainRepository<DomainModels.Model>
    {

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Model that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        DomainModels.Model GetByModelName(string modelName);

        /// <summary>
        /// Gets the unique Model that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        Task<DomainModels.Model> GetByModelNameAsync(string modelName);

        #endregion
    }
}
