/****************************
 * IReadableUnitOfWork.Auto.cs
 ****************************/
namespace CsfMetaWithIds.Common
{
    /// <summary>
    /// Readable Unit Of Work interface
    /// </summary>
    public partial interface IReadableUnitOfWork
        : IReadableUnitOfWorkSync,
        IReadableUnitOfWorkAsync
    {
    }
}
