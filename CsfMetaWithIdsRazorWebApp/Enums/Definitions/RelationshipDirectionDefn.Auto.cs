/****************************
 * RelationshipDirectionDefn.Auto.cs
 ****************************/
using System.Collections.Generic;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Infrastructure;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Definitions
{
    /// <summary>
    /// Definition providing information about the <see cref="RelationshipDirection" /> enumeration
    /// </summary>
    public partial class RelationshipDirectionDefn
        : EnumProviderBase<RelationshipDirection>
    {

        #region Constructors
        public RelationshipDirectionDefn()
            : base ()
        {
        }

        #endregion

        #region Instance Methods
        protected override void BuildDictionary()
        {
            Dictionary = new Dictionary<RelationshipDirection, string>
            {
                { RelationshipDirection.ToPrimary, "Consider the primary entity's role with respect to the secondary entity" },
                { RelationshipDirection.ToSecondary, "Consider the secondary entity's role with respect to the primary entity" }
            };
        }

        #endregion
    }
}
