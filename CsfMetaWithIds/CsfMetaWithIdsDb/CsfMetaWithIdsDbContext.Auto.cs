/****************************
 * CsfMetaWithIdsDbContext.Auto.cs
 ****************************/
namespace CsfMetaWithIds.CsfMetaWithIdsDb
{
    /// <summary>
    /// Database Context for the CsfMetaWithIds model, to be used when persisting and retrieving entities
    /// This class acts as an alias for the DbContext class that is appropriate to the particular Orm and Dbms that are in use
    /// </summary>
    public partial class CsfMetaWithIdsDbContext
        : EfCore.EfCoreCsfMetaWithIdsDbContext
    {

        #region Constructors
        public CsfMetaWithIdsDbContext()
            : base ()
        {
        }

        #endregion
    }
}
