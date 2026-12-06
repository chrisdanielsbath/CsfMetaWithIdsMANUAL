/****************************
 * ModelBlueprintAggregateRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using CsfMetaWithIds.Common;
using BlueprintModels = CsfMetaWithIds.Blueprint;
using CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintRepositoryInterfaces;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.BlueprintAggregateRepositories
{
    /// <summary>
    /// Aggregate Repository class for the <see cref="BlueprintModels.Model" /> entity
    /// </summary>
    public partial class ModelBlueprintAggregateRepository
        : BlueprintAggregateRepository<BlueprintModels.Model>,
        IModelBlueprintAggregateRepository
    {

        #region Instance Properties
        public IModelBlueprintRepository ModelBlueprintRepository
        {
            get
            {
                return (IModelBlueprintRepository)this.BlueprintRepository;
            }
        }

        #endregion

        #region Constructors
        public ModelBlueprintAggregateRepository(IReadWriteBlueprintAggregateRootRepository<BlueprintModels.Model> aggregateRootRepository)
            : base (aggregateRootRepository)
        {
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets an aggregate from the data store based on a business key
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        public override BlueprintModels.Model GetByBusinessKey(params object[] keyValues)
        {
            return ModelBlueprintRepository.GetAggregateByBusinessKey(keyValues);
        }

        /// <summary>
        /// Gets an aggregate from the data store based on a business key
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        public override async Task<BlueprintModels.Model> GetByBusinessKeyAsync(params object[] keyValues)
        {
            return await ModelBlueprintRepository.GetAggregateByBusinessKeyAsync(keyValues);
        }

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public BlueprintModels.Model GetByModelId(int modelId)
        {
            return ModelBlueprintRepository.GetAggregateByModelId(
                modelId);
        }

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.Model> GetByModelIdAsync(int modelId)
        {
            return await ModelBlueprintRepository.GetAggregateByModelIdAsync(
                modelId);
        }

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        public BlueprintModels.Model GetByModelName(string modelName)
        {
            return ModelBlueprintRepository.GetAggregateByModelName(
                modelName);
        }

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        public async Task<BlueprintModels.Model> GetByModelNameAsync(string modelName)
        {
            return await ModelBlueprintRepository.GetAggregateByModelNameAsync(
                modelName);
        }

        #endregion
    }
}
