/****************************
 * ICsfMetaWithIdsDbBlueprintUnitOfWork_TDbUnitOfWork.Auto.cs
 ****************************/
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb
{
    /// <summary>
    /// Blueprint Unit Of Work interface for the CsfMetaWithIds model with a specified DbUnitOfWork
    /// </summary>
    public partial interface ICsfMetaWithIdsDbBlueprintUnitOfWork<TDbUnitOfWork>
        : ICsfMetaWithIdsDbBlueprintUnitOfWork,
        IBlueprintUnitOfWork<TDbUnitOfWork>
        where TDbUnitOfWork : class, ITransactionalUnitOfWork
    {
    }
}
