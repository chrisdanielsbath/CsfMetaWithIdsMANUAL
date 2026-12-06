/****************************
 * CsfMetaWithIdsDbBlueprintAggregateRootRepository.Auto.cs
 ****************************/
using CsfMetaWithIds.Common;
using CsfMetaWithIds.Common.Blueprint;

namespace CsfMetaWithIds.CsfMetaWithIdsDb
{
    /// <summary>
    /// Basic aggregate root repository for the CsfMetaWithIds model, to be used when persisting and retrieving blueprint aggregates
    /// This class acts as a simplified form of the <see cref="BlueprintAggregateRootRepository{TAggregateRoot, TDbEntity, TBlueprintUnitOfWork, TDbUnitOfWork, TDbEntityAggregateRootRepository}" /> class that is appropriate to the particular data store in use
    /// </summary>
    public abstract partial class CsfMetaWithIdsDbBlueprintAggregateRootRepository<TBlueprintObj, TDbEntity, TDbUnitOfWork>
        : BlueprintAggregateRootRepository<TBlueprintObj, TDbEntity, ICsfMetaWithIdsDbBlueprintUnitOfWork<TDbUnitOfWork>, TDbUnitOfWork, IReadWriteEntityAggregateRootRepository<TDbEntity>>
        where TBlueprintObj : class
        where TDbEntity : class
        where TDbUnitOfWork : class, ITransactionalUnitOfWork
    {

        #region Constructors

        /// <summary>
        /// Initialises a new instance of the <see cref="CsfMetaWithIdsDbBlueprintAggregateRootRepository{TBlueprintObj, TDbEntity, TDbUnitOfWork}" /> class
        /// </summary>
        /// <param name="blueprintUnitOfWork"></param>
        /// <param name="dbEntityRepository"></param>
        public CsfMetaWithIdsDbBlueprintAggregateRootRepository(
            ICsfMetaWithIdsDbBlueprintUnitOfWork<TDbUnitOfWork> blueprintUnitOfWork,
            IReadWriteEntityAggregateRootRepository<TDbEntity> dbEntityRepository)
            : base (blueprintUnitOfWork, dbEntityRepository)
        {
        }

        #endregion
    }
}
