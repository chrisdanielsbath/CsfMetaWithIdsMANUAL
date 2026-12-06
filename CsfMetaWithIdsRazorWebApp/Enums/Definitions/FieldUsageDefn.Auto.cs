/****************************
 * FieldUsageDefn.Auto.cs
 ****************************/
using System.Collections.Generic;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Infrastructure;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Definitions
{
    /// <summary>
    /// Definition providing information about the <see cref="FieldUsage" /> enumeration
    /// </summary>
    public partial class FieldUsageDefn
        : EnumProviderBase<FieldUsage>
    {

        #region Constructors
        public FieldUsageDefn()
            : base ()
        {
        }

        #endregion

        #region Instance Methods
        protected override void BuildDictionary()
        {
            Dictionary = new Dictionary<FieldUsage, string>
            {
                { FieldUsage.Common, "The field should appear in both Domain models and Persistence models, as a physical field" },
                { FieldUsage.Implied, "The field should appear in both Domain models and Persistence models, as an implied field" },
                { FieldUsage.PersistenceOnly, "The field should appear in Persistence models only, as a physical field " },
                { FieldUsage.ImpliedInPersistenceOnly, "The field should appear in Persistence models only, as an implied field" },
                { FieldUsage.ImpliedInPersistence, "The field should appear as a physical field with Domain models, but should appear as an implied field within Persistence models" }
            };
        }

        #endregion
    }
}
