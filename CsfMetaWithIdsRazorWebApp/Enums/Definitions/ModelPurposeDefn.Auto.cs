/****************************
 * ModelPurposeDefn.Auto.cs
 ****************************/
using System.Collections.Generic;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Infrastructure;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Definitions
{
    /// <summary>
    /// Definition providing information about the <see cref="ModelPurpose" /> enumeration
    /// </summary>
    public partial class ModelPurposeDefn
        : EnumProviderBase<ModelPurpose>
    {

        #region Constructors
        public ModelPurposeDefn()
            : base ()
        {
        }

        #endregion

        #region Instance Methods
        protected override void BuildDictionary()
        {
            Dictionary = new Dictionary<ModelPurpose, string>
            {
                { ModelPurpose.Blueprint, "The model is designed to serve as a blueprint, from which persistence and domain models can be derived" },
                { ModelPurpose.Persistence, "The model describes the structure of the data which will be persisted, and therefore includes persistence-only concerns such as internal identifiers" },
                { ModelPurpose.Domain, "The model describes the structure of the data that will be meaningful to business users, and therefore excludes persistence-only concerns such as internal identifiers" },
                { ModelPurpose.Presentation, "The model describes the structure in which data will be presented, and therefore seeks to include only the information that is visible to the end-user (as far as possible)" }
            };
        }

        #endregion
    }
}
