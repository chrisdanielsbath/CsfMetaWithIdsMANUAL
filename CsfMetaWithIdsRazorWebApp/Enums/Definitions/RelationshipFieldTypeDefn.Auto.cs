/****************************
 * RelationshipFieldTypeDefn.Auto.cs
 ****************************/
using System.Collections.Generic;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Infrastructure;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Definitions
{
    /// <summary>
    /// Definition providing information about the <see cref="RelationshipFieldType" /> enumeration
    /// </summary>
    public partial class RelationshipFieldTypeDefn
        : EnumProviderBase<RelationshipFieldType>
    {

        #region Constructors
        public RelationshipFieldTypeDefn()
            : base ()
        {
        }

        #endregion

        #region Instance Methods
        protected override void BuildDictionary()
        {
            Dictionary = new Dictionary<RelationshipFieldType, string>
            {
                { RelationshipFieldType.RelationshipField, "A pair of fields within the standard variant of the Relationship" },
                { RelationshipFieldType.LogicalRelationshipField, "A pair of fields within the logical variant of the Relationship" },
                { RelationshipFieldType.LogicalBusinessRelationshipField, "A pair of business fields within the logical business variant of the Relationship" },
                { RelationshipFieldType.BusinessRelationshipField, "A pair of fields within the business variant of the Relationship" }
            };
        }

        #endregion
    }
}
