/****************************
 * IReadableBlueprintRepository.Auto.cs
 ****************************/
namespace CsfMetaWithIds.Common
{
    /// <summary>
    /// Readable Blueprint Repository Interface
    /// </summary>
    public partial interface IReadableBlueprintRepository<TBlueprintObj>
        : IReadableRepository<TBlueprintObj>,
        IReadableBlueprintSyncRepository<TBlueprintObj>,
        IReadableBlueprintAsyncRepository<TBlueprintObj>
        where TBlueprintObj : class
    {
    }
}
