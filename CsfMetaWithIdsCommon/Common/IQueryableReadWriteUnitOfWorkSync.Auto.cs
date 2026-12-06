/****************************
 * IQueryableReadWriteUnitOfWorkSync.Auto.cs
 ****************************/

namespace CsfMetaWithIds.Common
{
    /// <summary>
    /// Common Synchronous Queryable Read/Write Unit Of Work interface
    /// </summary>
    public partial interface IQueryableReadWriteUnitOfWorkSync
        : IReadWriteUnitOfWorkSync,
        IQueryableUnitOfWorkSync
    {
    }
}
