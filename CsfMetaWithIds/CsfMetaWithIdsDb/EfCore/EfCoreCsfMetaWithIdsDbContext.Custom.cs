/****************************
 * EfCoreCsfMetaWithIdsDbContext.Custom.cs
 ****************************/
namespace CsfMetaWithIds.CsfMetaWithIdsDb.EfCore
{
    /// <summary>
    /// EF Core Database Context for the CsfMetaModel model, to be used when persisting and retrieving entities
    /// This class acts as an alias for the DbContext class that is appropriate to the particular Dbms that is in use
    /// </summary>
    public partial class EfCoreCsfMetaWithIdsDbContext : EfCore.SqlServer.SqlServerCsfMetaWithIdsDbContext
    {

        #region Constructors
        public EfCoreCsfMetaWithIdsDbContext() : base ()
        {
        }

        #endregion
    }
}
