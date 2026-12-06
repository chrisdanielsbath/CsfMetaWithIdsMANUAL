/****************************
 * IReadWriteDomainSyncRepository.Auto.cs
 ****************************/
namespace CsfMetaWithIds.Common
{
    /// <summary>
    /// Synchronous Read/Write Domain Repository Interface
    /// </summary>
    public partial interface IReadWriteDomainSyncRepository<TDomainObj>
        : IReadableDomainSyncRepository<TDomainObj>,
        IReadWriteSyncRepository<TDomainObj>
        where TDomainObj : class
    {
    }
}
