/****************************
 * CsfMetaWithIdsDbDomainRepository.Auto.cs
 ****************************/
using CsfMetaWithIds.Common.Domain;

namespace CsfMetaWithIds.CsfMetaWithIdsDb
{
    /// <summary>
    /// Basic Repository for the CsfMetaWithIds model, to be used when persisting and retrieving domain objects
    /// This class acts as a simplified form of the <see cref="DomainRepository{TDomainObj, TBlueprintObj, TDomainUnitOfWork, TBlueprintUnitOfWork, TBlueprintAggregateRepository}" /> class that is appropriate to the particular data store in use
    /// </summary>
    public abstract partial class CsfMetaWithIdsDbDomainRepository<TDomainObj, TBlueprintObj, TBlueprintUnitOfWork>
        : DomainRepository<TDomainObj, TBlueprintObj, ICsfMetaWithIdsDbDomainUnitOfWork<TBlueprintUnitOfWork>, TBlueprintUnitOfWork, ICsfMetaWithIdsDbBlueprintAggregateRepository<TBlueprintObj>>
        where TDomainObj : class
        where TBlueprintObj : class
        where TBlueprintUnitOfWork : class, ICsfMetaWithIdsDbBlueprintUnitOfWork
    {

        #region Constructors

        /// <summary>
        /// Initialises a new instance of the <see cref="CsfMetaWithIdsDbDomainRepository{TDomainObj, TBlueprintObj, TBlueprintUnitOfWork}" /> class
        /// </summary>
        /// <param name="blueprintUnitOfWork"></param>
        /// <param name="blueprintAggregateRepository"></param>
        public CsfMetaWithIdsDbDomainRepository(
            ICsfMetaWithIdsDbDomainUnitOfWork<TBlueprintUnitOfWork> blueprintUnitOfWork,
            ICsfMetaWithIdsDbBlueprintAggregateRepository<TBlueprintObj> blueprintAggregateRepository)
            : base (blueprintUnitOfWork, blueprintAggregateRepository)
        {
        }

        #endregion
    }
}
