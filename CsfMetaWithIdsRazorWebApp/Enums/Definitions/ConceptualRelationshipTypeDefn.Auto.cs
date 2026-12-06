/****************************
 * ConceptualRelationshipTypeDefn.Auto.cs
 ****************************/
using System.Collections.Generic;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Infrastructure;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Definitions
{
    /// <summary>
    /// Definition providing information about the <see cref="ConceptualRelationshipType" /> enumeration
    /// </summary>
    public partial class ConceptualRelationshipTypeDefn
        : EnumProviderBase<ConceptualRelationshipType>
    {

        #region Constructors
        public ConceptualRelationshipTypeDefn()
            : base ()
        {
        }

        #endregion

        #region Instance Methods
        protected override void BuildDictionary()
        {
            Dictionary = new Dictionary<ConceptualRelationshipType, string>
            {
                { ConceptualRelationshipType.UniqueContainer, "The parent entity forms part of the unique identifier for the child entity, and acts as the unique container when the model is expressed in a hierarchical structure" },
                { ConceptualRelationshipType.Identifying, "The parent entity forms part of the unique identifier for the child entity, but does not act as the unique container" },
                { ConceptualRelationshipType.Descriptive, "The parent entity provides non-identifying, descriptive detail about the secondary entity" }
            };
        }

        #endregion
    }
}
