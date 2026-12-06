/****************************
 * IQueryableUnitOfWork.Auto.cs
 ****************************/

namespace CsfMetaWithIds.Common
{
    /// <summary>
    /// Common Queryable Unit Of Work interface
    /// </summary>
    public partial interface IQueryableUnitOfWork
        : IReadableUnitOfWork,
        IQueryableUnitOfWorkSync,
        IQueryableUnitOfWorkAsync
    {
    }
}
