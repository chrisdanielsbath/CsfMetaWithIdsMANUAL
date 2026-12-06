/****************************
 * CsfMetaWithIdsDbRepositoryBase.Auto.cs
 ****************************/
using CsfMetaWithIds.Common.EfCore;

namespace CsfMetaWithIds.CsfMetaWithIdsDb
{
    /// <summary>
    /// Basic Repository for the CsfMetaWithIds model, to be used when persisting and retrieving entities
    /// This class acts as an alias for the Repository class that is appropriate to the particular Orm and Dbms that are in use
    /// </summary>
    public abstract partial class CsfMetaWithIdsDbRepositoryBase<T>
        : EfCoreRepository<T>
        where T : class
    {

        #region Constructors
        public CsfMetaWithIdsDbRepositoryBase(CsfMetaWithIdsDbContext context)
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
