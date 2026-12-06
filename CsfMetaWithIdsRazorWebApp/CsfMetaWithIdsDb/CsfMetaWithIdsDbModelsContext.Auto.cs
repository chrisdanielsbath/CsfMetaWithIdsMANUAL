/****************************
 * CsfMetaWithIdsDbModelsContext.Auto.cs
 ****************************/
namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.CsfMetaWithIdsDb
{
    /// <summary>
    /// Database Context for the CsfMetaWithIds model, to be used when persisting and retrieving entities
    /// This class acts as an alias for the DbContext class that is appropriate to the particular Orm and Dbms that are in use
    /// </summary>
    public partial class CsfMetaWithIdsDbModelsContext
        : EfCore.EfCoreCsfMetaWithIdsDbModelsContext
    {

        #region Constructors
        public CsfMetaWithIdsDbModelsContext()
            : base ()
        {
        }

        #endregion
    }
}
