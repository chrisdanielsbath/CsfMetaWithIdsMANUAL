/****************************
 * IDomainUnitOfWork.Auto.cs
 ****************************/
namespace CsfMetaWithIds.Common
{
    /// <summary>
    /// Domain Unit Of Work interface
    /// </summary>
    public partial interface IDomainUnitOfWork
        : ITransactionalUnitOfWork,
        IDomainUnitOfWorkSync,
        IDomainUnitOfWorkAsync
    {
    }
}
