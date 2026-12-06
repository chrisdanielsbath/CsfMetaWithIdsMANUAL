/****************************
 * SimpleRelationshipTypeDefn.Auto.cs
 ****************************/
using System.Collections.Generic;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Infrastructure;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Definitions
{
    /// <summary>
    /// Definition providing information about the <see cref="SimpleRelationshipType" /> enumeration
    /// </summary>
    public partial class SimpleRelationshipTypeDefn
        : EnumProviderBase<SimpleRelationshipType>
    {

        #region Constructors
        public SimpleRelationshipTypeDefn()
            : base ()
        {
        }

        #endregion

        #region Instance Methods
        protected override void BuildDictionary()
        {
            Dictionary = new Dictionary<SimpleRelationshipType, string>
            {
                { SimpleRelationshipType.NestingRelationship, "Nesting is used to express the relationship" },
                { SimpleRelationshipType.ReferenceRelationship, "The identifier of a foreign object is provided in order to enable the relationship to be traversed" },
                { SimpleRelationshipType.SubtypeRelationship, "The details of a subtype and its supertype are combined in a single structure" },
                { SimpleRelationshipType.PassThrough, "The relationship forms part of the path between two entities, but it is not exposed within hierarchical renderings: it is \"collapsed\" or \"passed-through\") ." }
            };
        }

        #endregion
    }
}
