/****************************
 * IQueryableRepository.Auto.cs
 ****************************/
namespace CsfMetaWithIds.Common
{
    /// <summary>
    /// Queryable Repository Interface
    /// </summary>
    public partial interface IQueryableRepository<T>
        : IReadableRepository<T>,
        IQueryableSyncRepository<T>,
        IQueryableAsyncRepository<T>
        where T : class
    {
    }
}
