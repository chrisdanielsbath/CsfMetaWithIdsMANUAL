/****************************
 * ICsfMetaWithIdsDbBlueprintAggregateRepository.Auto.cs
 ****************************/
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb
{
    /// <summary>
    /// Basic aggregate repository interface for the CsfMetaWithIds model, to be used when persisting and retrieving blueprint aggregates
    /// </summary>
    public partial interface ICsfMetaWithIdsDbBlueprintAggregateRepository<TBlueprintObj>
        : IReadWriteBlueprintAggregateRepository<TBlueprintObj>
        where TBlueprintObj : class
    {
    }
}
