/****************************
 * ICsfMetaWithIdsDbBlueprintAggregateRootRepository.Auto.cs
 ****************************/
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb
{
    /// <summary>
    /// Basic aggregate root repository interface for the CsfMetaWithIds model, to be used when persisting and retrieving blueprint aggregates
    /// </summary>
    public partial interface ICsfMetaWithIdsDbBlueprintAggregateRootRepository<TBlueprintObj>
        : IReadWriteBlueprintAggregateRootRepository<TBlueprintObj>
        where TBlueprintObj : class
    {
    }
}
