/****************************
 * CsfMetaWithIdsDbBlueprintRepository.Auto.cs
 ****************************/
using CsfMetaWithIds.Common;
using CsfMetaWithIds.Common.Blueprint;

namespace CsfMetaWithIds.CsfMetaWithIdsDb
{
    /// <summary>
    /// Basic Repository for the CsfMetaWithIds model, to be used when persisting and retrieving blueprints
    /// This class acts as a simplified form of the <see cref="BlueprintRepository{TBlueprintObj, TDbEntity, TBlueprintUnitOfWork, TDbUnitOfWork, TDbEntityRepository}" /> class that is appropriate to the particular data store in use
    /// </summary>
    public abstract partial class CsfMetaWithIdsDbBlueprintRepository<TBlueprintObj, TDbEntity, TDbUnitOfWork>
        : BlueprintRepository<TBlueprintObj, TDbEntity, ICsfMetaWithIdsDbBlueprintUnitOfWork<TDbUnitOfWork>, TDbUnitOfWork, IReadWriteEntityRepository<TDbEntity>>,
        ICsfMetaWithIdsDbBlueprintRepository<TBlueprintObj>
        where TBlueprintObj : class
        where TDbEntity : class
        where TDbUnitOfWork : class, ICsfMetaWithIdsDbUnitOfWork
    {

        #region Constructors

        /// <summary>
        /// Initialises a new instance of the <see cref="CsfMetaWithIdsDbBlueprintRepository{TBlueprintObj, TDbEntity, TDbUnitOfWork}" /> class
        /// </summary>
        /// <param name="blueprintUnitOfWork"></param>
        /// <param name="dbEntityRepository"></param>
        public CsfMetaWithIdsDbBlueprintRepository(
            ICsfMetaWithIdsDbBlueprintUnitOfWork<TDbUnitOfWork> blueprintUnitOfWork,
            ICsfMetaWithIdsDbRepository<TDbEntity> dbEntityRepository)
            : base (blueprintUnitOfWork, dbEntityRepository)
        {
        }

        #endregion
    }
}
