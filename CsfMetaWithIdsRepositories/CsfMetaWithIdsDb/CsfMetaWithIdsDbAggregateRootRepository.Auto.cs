/****************************
 * CsfMetaWithIdsDbAggregateRootRepository.Auto.cs
 ****************************/
namespace CsfMetaWithIds.CsfMetaWithIdsDb
{
    /// <summary>
    /// Basic aggregate root repository for the CsfMetaWithIds model, to be used when persisting and retrieving aggregates
    /// This class acts as an alias for the AggregateRootRepository class that is appropriate to the particular Orm and Dbms that are in use
    /// </summary>
    public abstract partial class CsfMetaWithIdsDbAggregateRootRepository<TAggregateRoot>
        : CsfMetaWithIdsDbAggregateRootRepositoryBase<TAggregateRoot>,
        ICsfMetaWithIdsDbAggregateRootRepository<TAggregateRoot>
        where TAggregateRoot : class
    {

        #region Constructors

        /// <summary>
        /// Initialises a new instance of the <see cref="CsfMetaWithIdsDbAggregateRootRepository{TAggregateRoot}" /> class
        /// </summary>
        /// <param name="dbUnitOfWork"></param>
        public CsfMetaWithIdsDbAggregateRootRepository(CsfMetaWithIdsDbUnitOfWork dbUnitOfWork)
            : base (dbUnitOfWork.DbContext)
        {
            DbUnitOfWork = dbUnitOfWork;
        }

        #endregion

        #region Instance Properties
        public CsfMetaWithIdsDbUnitOfWork DbUnitOfWork { get; private set; }

        #endregion
    }
}
