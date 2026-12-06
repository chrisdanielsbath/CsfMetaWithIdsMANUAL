/****************************
 * ModelAggregateRepository.Auto.cs
 ****************************/
using System.Threading.Tasks;
using CsfMetaWithIds.Common;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.AggregateRepositories
{
    /// <summary>
    /// Aggregate Repository class for the <see cref="DbEntities.Model" /> entity
    /// </summary>
    public partial class ModelAggregateRepository
        : ReadableEntityAggregateRepository<DbEntities.Model>,
        IModelAggregateRepository
    {

        #region Instance Properties
        public IModelRepository ModelRepository
        {
            get
            {
                return (IModelRepository)EntityRepository;
            }
        }

        #endregion

        #region Constructors
        public ModelAggregateRepository(ICsfMetaWithIdsDbAggregateRootRepository<DbEntities.Model> aggregateRootRepository)
            : base (aggregateRootRepository)
        {
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public DbEntities.Model GetByModelId(int modelId)
        {
            return ModelRepository.GetAggregateByModelId(
                modelId);
        }

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelId
        /// </summary>
        /// <param name="modelId"></param>
        /// <returns></returns>
        public async Task<DbEntities.Model> GetByModelIdAsync(int modelId)
        {
            return await ModelRepository.GetAggregateByModelIdAsync(
                modelId);
        }

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        public DbEntities.Model GetByModelName(string modelName)
        {
            return ModelRepository.GetAggregateByModelName(
                modelName);
        }

        /// <summary>
        /// Gets the unique Model aggregate that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        public async Task<DbEntities.Model> GetByModelNameAsync(string modelName)
        {
            return await ModelRepository.GetAggregateByModelNameAsync(
                modelName);
        }

        #endregion
    }
}
