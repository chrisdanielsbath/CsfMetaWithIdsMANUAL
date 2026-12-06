/****************************
 * ICsfMetaWithIdsDbDomainUnitOfWork_TBlueprintUnitOfWork.Auto.cs
 ****************************/
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb
{
    /// <summary>
    /// Domain Unit Of Work interface for the CsfMetaWithIds model with a specified BlueprintUnitOfWork
    /// </summary>
    public partial interface ICsfMetaWithIdsDbDomainUnitOfWork<TBlueprintUnitOfWork>
        : ICsfMetaWithIdsDbDomainUnitOfWork,
        IDomainUnitOfWork<TBlueprintUnitOfWork>
        where TBlueprintUnitOfWork : class, IBlueprintUnitOfWork
    {
    }
}
