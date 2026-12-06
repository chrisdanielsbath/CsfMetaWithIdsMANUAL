/****************************
 * IBlueprintUnitOfWorkAsync.Auto.cs
 ****************************/
namespace CsfMetaWithIds.Common
{
    /// <summary>
    /// Asynchronous Blueprint Unit Of Work interface
    /// </summary>
    public partial interface IBlueprintUnitOfWorkAsync
        : IBlueprintUnitOfWorkBase,
        ITransactionalUnitOfWorkAsync
    {
    }
}
