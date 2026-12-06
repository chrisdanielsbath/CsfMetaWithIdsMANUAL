/****************************
 * IModelBlueprintRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using BlueprintModels = CsfMetaWithIds.Blueprint;
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositoryInterfaces
{
    /// <summary>
    /// Repository interface for the <see cref="BlueprintModels.Model" /> entity
    /// </summary>
    public partial interface IModelBlueprintRepository
        : IReadWriteBlueprintAggregateRootRepository<BlueprintModels.Model>
    {

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Model that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        BlueprintModels.Model GetByModelId(int modelId);

        /// <summary>
        /// Gets the unique Model that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        Task<BlueprintModels.Model> GetByModelIdAsync(int modelId);

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        BlueprintModels.Model GetAggregateByModelId(int modelId);

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        Task<BlueprintModels.Model> GetAggregateByModelIdAsync(int modelId);

        /// <summary>
        /// Gets the unique Model that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        BlueprintModels.Model GetByModelName(string modelName);

        /// <summary>
        /// Gets the unique Model that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        Task<BlueprintModels.Model> GetByModelNameAsync(string modelName);

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        BlueprintModels.Model GetAggregateByModelName(string modelName);

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        Task<BlueprintModels.Model> GetAggregateByModelNameAsync(string modelName);

        #endregion
    }
}
