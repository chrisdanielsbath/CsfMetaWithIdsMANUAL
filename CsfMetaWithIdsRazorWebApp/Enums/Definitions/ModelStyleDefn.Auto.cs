/****************************
 * ModelStyleDefn.Auto.cs
 ****************************/
using System.Collections.Generic;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Infrastructure;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Definitions
{
    /// <summary>
    /// Definition providing information about the <see cref="ModelStyle" /> enumeration
    /// </summary>
    public partial class ModelStyleDefn
        : EnumProviderBase<ModelStyle>
    {

        #region Constructors
        public ModelStyleDefn()
            : base ()
        {
        }

        #endregion

        #region Instance Methods
        protected override void BuildDictionary()
        {
            Dictionary = new Dictionary<ModelStyle, string>
            {
                { ModelStyle.Relational, "The model is a Relational model, reflecting all relationships between entities" },
                { ModelStyle.Hierarchical, "The model is a Hierarchical model, reflecting only those relationships between entities that are expressed through nesting" },
                { ModelStyle.FullyNormalised, "The model is a Fully Normalised, generalised model, in which many-to-many tables are used extensively" }
            };
        }

        #endregion
    }
}
