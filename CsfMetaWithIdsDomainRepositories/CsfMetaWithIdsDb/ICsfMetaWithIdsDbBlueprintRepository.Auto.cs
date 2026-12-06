/****************************
 * ICsfMetaWithIdsDbBlueprintRepository.Auto.cs
 ****************************/
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb
{
    /// <summary>
    /// Basic Repository interface for the CsfMetaWithIds model, to be used when persisting and retrieving blueprint objects
    /// </summary>
    public partial interface ICsfMetaWithIdsDbBlueprintRepository<TBlueprintObj>
        : IReadWriteBlueprintRepository<TBlueprintObj>
        where TBlueprintObj : class
    {
    }
}
