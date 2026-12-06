/****************************
 * IModelBlueprintAggregateRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using CsfMetaWithIds.Common;
using BlueprintModels = CsfMetaWithIds.Blueprint;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositoryInterfaces
{
    /// <summary>
    /// Aggregate Repository interface for the <see cref="BlueprintModels.Model" /> entity
    /// </summary>
    public partial interface IModelBlueprintAggregateRepository
        : ICsfMetaWithIdsDbBlueprintAggregateRepository<BlueprintModels.Model>
    {

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        BlueprintModels.Model GetByModelId(int modelId);

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        Task<BlueprintModels.Model> GetByModelIdAsync(int modelId);

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        BlueprintModels.Model GetByModelName(string modelName);

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        Task<BlueprintModels.Model> GetByModelNameAsync(string modelName);

        #endregion
    }
}
