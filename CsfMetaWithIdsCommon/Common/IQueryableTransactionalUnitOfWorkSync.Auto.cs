/****************************
 * IQueryableTransactionalUnitOfWorkSync.Auto.cs
 ****************************/

namespace CsfMetaWithIds.Common
{
    /// <summary>
    /// Common Synchronous Queryable Transactional Unit Of Work interface
    /// </summary>
    public partial interface IQueryableTransactionalUnitOfWorkSync
        : ITransactionalUnitOfWorkSync,
        IQueryableUnitOfWorkSync
    {
    }
}
