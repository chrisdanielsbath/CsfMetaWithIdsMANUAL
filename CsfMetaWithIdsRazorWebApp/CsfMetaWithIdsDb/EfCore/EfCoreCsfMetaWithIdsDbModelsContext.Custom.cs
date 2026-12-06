/****************************
 * EfCoreCsfMetaWithIdsDbModelsContext.Custom.cs
 ****************************/
namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb.EfCore
{
    /// <summary>
    /// EF Core Database Context for the CsfMetaWithIds model, to be used when persisting and retrieving entities
    /// This class acts as an alias for the DbContext class that is appropriate to the particular Dbms that is in use
    /// </summary>
    public partial class EfCoreCsfMetaWithIdsDbModelsContext
        : EfCore.SqlServer.SqlServerCsfMetaWithIdsDbModelsContext
    {

        #region Constructors
        public EfCoreCsfMetaWithIdsDbModelsContext()
            : base ()
        {
        }

        #endregion
    }
}
