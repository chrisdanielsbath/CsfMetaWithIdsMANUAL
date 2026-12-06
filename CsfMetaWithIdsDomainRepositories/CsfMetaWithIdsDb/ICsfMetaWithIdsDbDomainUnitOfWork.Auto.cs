/****************************
 * ICsfMetaWithIdsDbDomainUnitOfWork.Auto.cs
 ****************************/
using CsfMetaWithIds.Common;
using CsfMetaWithIds.CsfMetaWithIdsDb.DomainRepositoryInterfaces;

namespace CsfMetaWithIds.CsfMetaWithIdsDb
{
    /// <summary>
    /// Domain Unit Of Work interface for the CsfMetaWithIds model
    /// </summary>
    public partial interface ICsfMetaWithIdsDbDomainUnitOfWork
        : IDomainUnitOfWork
    {

        #region Instance Properties
        IModelDomainRepository Models { get; }

        #endregion
    }
}
