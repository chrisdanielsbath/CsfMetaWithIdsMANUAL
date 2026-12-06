/****************************
 * CsfMetaWithIdsDbBlueprintAggregateRepository.Auto.cs
 ****************************/
using CsfMetaWithIds.Common;

namespace CsfMetaWithIds.CsfMetaWithIdsDb
{
    /// <summary>
    /// Basic aggregate repository for the CsfMetaWithIds model, to be used when persisting and retrieving blueprint aggregates
    /// This class acts as a specialised form of the <see cref="BlueprintAggregateRepository{TBlueprintObj}" /> class that is appropriate to the particular data store in use
    /// </summary>
    public abstract partial class CsfMetaWithIdsDbBlueprintAggregateRepository<TBlueprintObj>
        : BlueprintAggregateRepository<TBlueprintObj>
        where TBlueprintObj : class
    {

        #region Constructors

        /// <summary>
        /// Initialises a new instance of the <see cref="CsfMetaWithIdsDbBlueprintAggregateRepository{TBlueprintObj}" /> class
        /// </summary>
        /// <param name="blueprintAggregateRootRepository"></param>
        public CsfMetaWithIdsDbBlueprintAggregateRepository(ICsfMetaWithIdsDbBlueprintAggregateRootRepository<TBlueprintObj> blueprintAggregateRootRepository)
            : base (blueprintAggregateRootRepository)
        {
        }

        #endregion
    }
}
