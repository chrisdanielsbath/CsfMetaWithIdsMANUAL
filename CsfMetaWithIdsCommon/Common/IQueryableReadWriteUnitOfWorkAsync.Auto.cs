/****************************
 * IQueryableReadWriteUnitOfWorkAsync.Auto.cs
 ****************************/

namespace CsfMetaWithIds.Common
{
    /// <summary>
    /// Common Asynchronous Queryable Read/Write Unit Of Work interface
    /// </summary>
    public partial interface IQueryableReadWriteUnitOfWorkAsync
        : IReadWriteUnitOfWorkAsync,
        IQueryableUnitOfWorkAsync
    {
    }
}
