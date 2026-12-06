/****************************
 * IndexFieldTypeDefn.Auto.cs
 ****************************/
using System.Collections.Generic;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Infrastructure;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Definitions
{
    /// <summary>
    /// Definition providing information about the <see cref="IndexFieldType" /> enumeration
    /// </summary>
    public partial class IndexFieldTypeDefn
        : EnumProviderBase<IndexFieldType>
    {

        #region Constructors
        public IndexFieldTypeDefn()
            : base ()
        {
        }

        #endregion

        #region Instance Methods
        protected override void BuildDictionary()
        {
            Dictionary = new Dictionary<IndexFieldType, string>
            {
                { IndexFieldType.IndexField, "A field within the standard variant of the Index" },
                { IndexFieldType.LogicalIndexField, "A field within the logical variant of the Index" },
                { IndexFieldType.LogicalBusinessField, "A business field within the logical business variant of the Index" },
                { IndexFieldType.BusinessField, "A field within the business variant of the Index" }
            };
        }

        #endregion
    }
}
