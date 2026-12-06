/****************************
 * IBlueprintUnitOfWork.Auto.cs
 ****************************/
namespace CsfMetaWithIds.Common
{
    /// <summary>
    /// Blueprint Unit Of Work interface
    /// </summary>
    public partial interface IBlueprintUnitOfWork
        : ITransactionalUnitOfWork,
        IBlueprintUnitOfWorkSync,
        IBlueprintUnitOfWorkAsync
    {
    }
}
