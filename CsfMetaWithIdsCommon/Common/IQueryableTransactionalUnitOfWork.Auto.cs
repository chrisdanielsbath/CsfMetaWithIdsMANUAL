/****************************
 * IQueryableTransactionalUnitOfWork.Auto.cs
 ****************************/

namespace CsfMetaWithIds.Common
{
    /// <summary>
    /// Common Queryable Read/Write Unit Of Work interface
    /// </summary>
    public partial interface IQueryableTransactionalUnitOfWork
        : ITransactionalUnitOfWork,
        IQueryableUnitOfWorkSync,
        IQueryableUnitOfWorkAsync
    {
    }
}
