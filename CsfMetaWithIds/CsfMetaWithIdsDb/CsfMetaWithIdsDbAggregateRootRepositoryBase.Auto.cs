/****************************
 * CsfMetaWithIdsDbAggregateRootRepositoryBase.Auto.cs
 ****************************/
using CsfMetaWithIds.Common.EfCore;

namespace CsfMetaWithIds.CsfMetaWithIdsDb
{
    /// <summary>
    /// Basic aggregate root repository for the CsfMetaWithIds model, to be used when persisting and retrieving aggregates
    /// This class acts as an alias for the <see cref="AggregateRootRepository{TDomainObj, TDbEntity, ICsfMetaWithIdsDbDomainUnitOfWork{TDbUnitOfWork}, TDbUnitOfWork, IEntityRepository{TDbEntity}}" /> class that is appropriate to the particular Orm and Dbms that are in use
    /// </summary>
    public abstract partial class CsfMetaWithIdsDbAggregateRootRepositoryBase<TAggregateRoot>
        : EfCoreAggregateRootRepository<TAggregateRoot>
        where TAggregateRoot : class
    {

        #region Constructors

        /// <summary>
        /// Initialises a new instance of the <see cref="CsfMetaWithIdsDbAggregateRootRepositoryBase{TAggregateRoot}" /> class
        /// </summary>
        /// <param name="context"></param>
        public CsfMetaWithIdsDbAggregateRootRepositoryBase(CsfMetaWithIdsDbContext context)
            : base (context)
        {
            DbContext = context;
        }

        #endregion

        #region Instance Properties
        public CsfMetaWithIdsDbContext DbContext { get; private set; }

        #endregion
    }
}
