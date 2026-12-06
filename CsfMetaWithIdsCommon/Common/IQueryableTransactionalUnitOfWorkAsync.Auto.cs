/****************************
 * IQueryableTransactionalUnitOfWorkAsync.Auto.cs
 ****************************/

namespace CsfMetaWithIds.Common
{
    /// <summary>
    /// Common Asynchronous Queryable Transactional Unit Of Work interface
    /// </summary>
    public partial interface IQueryableTransactionalUnitOfWorkAsync
        : ITransactionalUnitOfWorkAsync,
        IQueryableUnitOfWorkAsync
    {
    }
}
