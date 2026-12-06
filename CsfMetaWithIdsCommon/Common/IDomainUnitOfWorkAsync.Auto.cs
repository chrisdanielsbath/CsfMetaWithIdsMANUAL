/****************************
 * IDomainUnitOfWorkAsync.Auto.cs
 ****************************/
namespace CsfMetaWithIds.Common
{
    /// <summary>
    /// Asynchronous Domain Unit Of Work interface
    /// </summary>
    public partial interface IDomainUnitOfWorkAsync
        : IDomainUnitOfWorkBase,
        ITransactionalUnitOfWorkAsync
    {
    }
}
