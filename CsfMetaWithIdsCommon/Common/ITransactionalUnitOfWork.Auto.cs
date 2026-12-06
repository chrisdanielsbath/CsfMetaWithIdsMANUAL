/****************************
 * ITransactionalUnitOfWork.Auto.cs
 ****************************/
namespace CsfMetaWithIds.Common
{
    /// <summary>
    /// Transactional Unit Of Work interface
    /// </summary>
    public partial interface ITransactionalUnitOfWork
        : IReadWriteUnitOfWork,
        ITransactionalUnitOfWorkSync,
        ITransactionalUnitOfWorkAsync
    {
    }
}
