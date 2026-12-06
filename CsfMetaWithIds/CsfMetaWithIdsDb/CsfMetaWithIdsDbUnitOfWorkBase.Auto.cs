/****************************
 * CsfMetaWithIdsDbUnitOfWorkBase.Auto.cs
 ****************************/
using CsfMetaWithIds.Common.EfCore;

namespace CsfMetaWithIds.CsfMetaWithIdsDb
{
    /// <summary>
    /// Base Unit Of Work class for the CsfMetaWithIds model, to be used when persisting and retrieving entities
    /// This class acts as an alias for the UnitOfWork class that is appropriate to the Orm that is in use
    /// </summary>
    public partial class CsfMetaWithIdsDbUnitOfWorkBase
        : EfCoreUnitOfWork<CsfMetaWithIdsDbContext>
    {

        #region Constructors
        public CsfMetaWithIdsDbUnitOfWorkBase(CsfMetaWithIdsDbContext dbContext)
            : base (dbContext)
        {
            DbContext = dbContext;
        }

        #endregion

        #region Instance Properties
        public CsfMetaWithIdsDbContext DbContext { get; private set; }

        #endregion
    }
}
