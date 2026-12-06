/****************************
 * IQueryableBlueprintRepository.Auto.cs
 ****************************/
namespace CsfMetaWithIds.Common
{
    /// <summary>
    /// Queryable Repository interface for a relational data store
    /// </summary>
    public partial interface IQueryableBlueprintRepository<TBlueprintObj>
        : IReadableBlueprintRepository<TBlueprintObj>,
        IQueryableBlueprintSyncRepository<TBlueprintObj>,
        IQueryableBlueprintAsyncRepository<TBlueprintObj>
        where TBlueprintObj : class
    {
    }
}
