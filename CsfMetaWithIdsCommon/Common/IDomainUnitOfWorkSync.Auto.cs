/****************************
 * IDomainUnitOfWorkSync.Auto.cs
 ****************************/
namespace CsfMetaWithIds.Common
{
    /// <summary>
    /// Synchronous Domain Unit Of Work interface
    /// </summary>
    public partial interface IDomainUnitOfWorkSync
        : IDomainUnitOfWorkBase,
        ITransactionalUnitOfWorkSync
    {
    }
}
