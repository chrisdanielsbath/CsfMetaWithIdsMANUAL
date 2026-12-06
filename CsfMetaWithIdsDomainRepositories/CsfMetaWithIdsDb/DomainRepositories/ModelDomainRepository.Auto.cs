/****************************
 * ModelDomainRepository.Auto.cs
 ****************************/
using System.Collections.Generic;
using System.Threading.Tasks;
using BlueprintModels = CsfMetaWithIds.Blueprint;
using DomainModels = CsfMetaWithIds.Domain;
using CsfMetaWithIds.CsfMetaWithIdsDb.DomainRepositoryInterfaces;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.DomainRepositories
{
    /// <summary>
    /// Repository class for the <see cref="DomainModels.Model" /> entity
    /// </summary>
    public partial class ModelDomainRepository
        : CsfMetaWithIdsDbDomainRepository<DomainModels.Model, BlueprintModels.Model, ICsfMetaWithIdsDbBlueprintUnitOfWork>,
        IModelDomainRepository
    {

        #region Instance Properties
        private ICsfMetaWithIdsDbBlueprintUnitOfWork CsfMetaWithIdsDbBlueprintUnitOfWork
        {
            get
            {
                return BlueprintUnitOfWork;
            }
        }

        #endregion

        #region Constructors
        public ModelDomainRepository(
            ICsfMetaWithIdsDbDomainUnitOfWork<ICsfMetaWithIdsDbBlueprintUnitOfWork> domainUnitOfWork,
            ICsfMetaWithIdsDbBlueprintAggregateRepository<BlueprintModels.Model> blueprintAggregateRepository)
            : base (domainUnitOfWork, blueprintAggregateRepository)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately in each concrete class

        /// <summary>
        /// Converts a domain object to a blueprint object
        /// </summary>
        /// <param name="domainObj"></param>
        /// <returns></returns>
        protected override BlueprintModels.Model ToBlueprintObj(DomainModels.Model domainObj)
        {
            return (BlueprintModels.Model)DomainUnitOfWork.ToBlueprintMapper.Map(
                domainObj,
                typeof(DomainModels.Model),
                typeof(BlueprintModels.Model));
        }

        /// <summary>
        /// Converts a set of domain objects to a set of blueprint objects
        /// </summary>
        /// <param name="domainObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<BlueprintModels.Model> ToBlueprintObjects(IEnumerable<DomainModels.Model> domainObjects)
        {
            return (IEnumerable<BlueprintModels.Model>)DomainUnitOfWork.ToBlueprintMapper.Map(
                domainObjects,
                typeof(IEnumerable<DomainModels.Model>),
                typeof(IEnumerable<BlueprintModels.Model>));
        }

        /// <summary>
        /// Converts a blueprint object to a domain object
        /// </summary>
        /// <param name="blueprintObj"></param>
        /// <returns></returns>
        protected override DomainModels.Model ToDomainObject(BlueprintModels.Model blueprintObj)
        {
            return (DomainModels.Model)DomainUnitOfWork.FromBlueprintMapper.Map(
                blueprintObj,
                typeof(BlueprintModels.Model),
                typeof(DomainModels.Model));
        }

        /// <summary>
        /// Converts a set of blueprint objects to a set of domain objects
        /// </summary>
        /// <param name="blueprintObjects"></param>
        /// <returns></returns>
        protected override IEnumerable<DomainModels.Model> ToDomainObjects(IEnumerable<BlueprintModels.Model> blueprintObjects)
        {
            return (IEnumerable<DomainModels.Model>)DomainUnitOfWork.FromBlueprintMapper.Map(
                blueprintObjects,
                typeof(IEnumerable<BlueprintModels.Model>),
                typeof(IEnumerable<DomainModels.Model>));
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Model that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        public DomainModels.Model GetByModelName(string modelName)
        {
            // get the blueprint aggregate
            BlueprintModels.Model model =
                BlueprintUnitOfWork.ModelAggregates.GetByModelName(
                    modelName);

            // map it to a domain object
            return (DomainModels.Model)DomainUnitOfWork.FromBlueprintMapper.Map(
                model,
                typeof(BlueprintModels.Model),
                typeof(DomainModels.Model));
        }

        /// <summary>
        /// Gets the unique Model that is identified by the specified ModelName
        /// </summary>
        /// <param name="modelName"></param>
        /// <returns></returns>
        public async Task<DomainModels.Model> GetByModelNameAsync(string modelName)
        {
            // get the blueprint aggregate
            BlueprintModels.Model model =
                await BlueprintUnitOfWork.ModelAggregates.GetByModelNameAsync(
                    modelName);

            // map it to a domain object
            return (DomainModels.Model)DomainUnitOfWork.FromBlueprintMapper.Map(
                model,
                typeof(BlueprintModels.Model),
                typeof(DomainModels.Model));
        }

        #endregion
    }
}
