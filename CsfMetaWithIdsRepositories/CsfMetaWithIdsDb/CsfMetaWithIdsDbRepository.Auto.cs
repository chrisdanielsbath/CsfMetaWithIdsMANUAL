/****************************
 * CsfMetaWithIdsDbRepository.Auto.cs
 ****************************/
namespace CsfMetaWithIds.CsfMetaWithIdsDb
{
    /// <summary>
    /// Basic Repository for the CsfMetaWithIds model, to be used when persisting and retrieving entities
    /// This class acts as an alias for the Repository class that is appropriate to the particular Orm and Dbms that are in use
    /// </summary>
    public abstract partial class CsfMetaWithIdsDbRepository<T>
        : CsfMetaWithIdsDbRepositoryBase<T>, ICsfMetaWithIdsDbRepository<T>
        where T : class
    {

        #region Constructors
        public CsfMetaWithIdsDbRepository(CsfMetaWithIdsDbUnitOfWork dbUnitOfWork)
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
