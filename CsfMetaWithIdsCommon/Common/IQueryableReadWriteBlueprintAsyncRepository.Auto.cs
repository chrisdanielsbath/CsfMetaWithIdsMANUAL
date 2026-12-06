/****************************
 * IQueryableReadWriteBlueprintAsyncRepository.Auto.cs
 ****************************/
namespace CsfMetaWithIds.Common
{
    /// <summary>
    /// Asynchronous Queryable Read/Write Blueprint Repository interface
    /// </summary>
    public partial interface IQueryableReadWriteBlueprintAsyncRepository<TBlueprint>
        : IReadWriteBlueprintAsyncRepository<TBlueprint>,
        IQueryableBlueprintAsyncRepository<TBlueprint>
        where TBlueprint : class
    {
    }
}
