/****************************
 * IQueryableEntityAggregateRootAsyncRepository.Auto.cs
 ****************************/
namespace CsfMetaWithIds.Common
{
    /// <summary>
    /// Asynchronous Queryable Repository Interface for Aggregate Root Entities
    /// </summary>
    public partial interface IQueryableEntityAggregateRootAsyncRepository<TAggregateRoot>
        : IReadableEntityAggregateRootAsyncRepository<TAggregateRoot>,
        IQueryableAsyncRepository<TAggregateRoot>
        where TAggregateRoot : class
    {
    }
}
