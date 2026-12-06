/****************************
 * IQueryableReadWriteDomainAsyncRepository.Auto.cs
 ****************************/
namespace CsfMetaWithIds.Common
{
    /// <summary>
    /// Asynchronous Queryable Read/Write Domain Repository Interface
    /// </summary>
    public partial interface IQueryableReadWriteDomainAsyncRepository<TDomainObj>
        : IReadWriteDomainAsyncRepository<TDomainObj>,
        IQueryableDomainAsyncRepository<TDomainObj>
        where TDomainObj : class
    {
    }
}
