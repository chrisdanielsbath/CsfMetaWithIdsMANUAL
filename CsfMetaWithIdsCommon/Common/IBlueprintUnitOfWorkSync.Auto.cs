/****************************
 * IBlueprintUnitOfWorkSync.Auto.cs
 ****************************/
namespace CsfMetaWithIds.Common
{
    /// <summary>
    /// Synchronous Blueprint Unit Of Work interface
    /// </summary>
    public partial interface IBlueprintUnitOfWorkSync
        : IBlueprintUnitOfWorkBase,
        ITransactionalUnitOfWorkSync
    {
    }
}
