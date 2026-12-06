/****************************
 * ICsfMetaWithIdsDbAggregateRootRepository.Auto.cs
 ****************************/
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb
{
    /// <summary>
    /// Basic aggregate root repository interface for the CsfMetaWithIds model, to be used when persisting and retrieving aggregates
    /// </summary>
    public partial interface ICsfMetaWithIdsDbAggregateRootRepository<TAggregateRoot>
        : IReadWriteEntityAggregateRootRepository<TAggregateRoot>
        where TAggregateRoot : class
    {
    }
}
