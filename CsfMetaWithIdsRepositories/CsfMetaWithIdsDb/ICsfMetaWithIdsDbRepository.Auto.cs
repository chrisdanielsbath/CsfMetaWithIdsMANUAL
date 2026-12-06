/****************************
 * ICsfMetaWithIdsDbRepository.Auto.cs
 ****************************/
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb
{
    /// <summary>
    /// Basic Repository Interface for the CsfMetaWithIds model, to be used when persisting and retrieving entities
    /// </summary>
    public partial interface ICsfMetaWithIdsDbRepository<T>
        : IQueryableReadWriteEntityRepository<T>
        where T : class
    {
    }
}
