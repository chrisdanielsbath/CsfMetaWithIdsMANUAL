/****************************
 * IModelRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="DbEntities.Model" /> entity
    /// </summary>
    public partial interface IModelRepository
        : ICsfMetaWithIdsDbRepository<DbEntities.Model>,
        ICsfMetaWithIdsDbAggregateRootRepository<DbEntities.Model>
    {

        #region Methods that return Ids

        /// <summary>
        /// Gets the ModelId of the unique Model that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        int GetModelIdByModelName(string modelName);

        /// <summary>
        /// Gets the ModelId of the unique Model that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        Task<int> GetModelIdByModelNameAsync(string modelName);

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Model that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        DbEntities.Model GetByModelId(int? modelId);

        /// <summary>
        /// Gets the unique Model that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        Task<DbEntities.Model> GetByModelIdAsync(int? modelId);

        /// <summary>
        /// Gets the unique Rich Model that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        DbEntities.Model GetRichEntityByModelId(int? modelId);

        /// <summary>
        /// Gets the unique Rich Model that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        Task<DbEntities.Model> GetRichEntityByModelIdAsync(int? modelId);

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        DbEntities.Model GetAggregateByModelId(int? modelId);

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        Task<DbEntities.Model> GetAggregateByModelIdAsync(int? modelId);

        /// <summary>
        /// Gets the unique Model that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        DbEntities.Model GetByModelName(string modelName);

        /// <summary>
        /// Gets the unique Model that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        Task<DbEntities.Model> GetByModelNameAsync(string modelName);

        /// <summary>
        /// Gets the unique Rich Model that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        DbEntities.Model GetRichEntityByModelName(string modelName);

        /// <summary>
        /// Gets the unique Rich Model that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        Task<DbEntities.Model> GetRichEntityByModelNameAsync(string modelName);

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        DbEntities.Model GetAggregateByModelName(string modelName);

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        Task<DbEntities.Model> GetAggregateByModelNameAsync(string modelName);

        #endregion
    }
}
