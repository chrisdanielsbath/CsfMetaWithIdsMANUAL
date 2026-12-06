/****************************
 * IReadWriteBlueprintAggregateRootRepository.Auto.cs
 ****************************/
namespace CsfMetaWithIds.Common
{
    /// <summary>
    /// ReadWrite Repository Interface for Blueprint Aggregate Roots
    /// </summary>
    public partial interface IReadWriteBlueprintAggregateRootRepository<TAggregateRoot>
        : IReadableBlueprintAggregateRootRepository<TAggregateRoot>,
        IReadWriteBlueprintRepository<TAggregateRoot>,
        IReadWriteBlueprintAggregateRootSyncRepository<TAggregateRoot>,
        IReadWriteBlueprintAggregateRootAsyncRepository<TAggregateRoot>
        where TAggregateRoot : class
    {
    }
}
