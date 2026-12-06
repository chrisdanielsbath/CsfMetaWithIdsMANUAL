/****************************
 * IndexTypeDefn.Auto.cs
 ****************************/
using System.Collections.Generic;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Infrastructure;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Definitions
{
    /// <summary>
    /// Definition providing information about the <see cref="IndexType" /> enumeration
    /// </summary>
    public partial class IndexTypeDefn
        : EnumProviderBase<IndexType>
    {

        #region Constructors
        public IndexTypeDefn()
            : base ()
        {
        }

        #endregion

        #region Instance Methods
        protected override void BuildDictionary()
        {
            Dictionary = new Dictionary<IndexType, string>
            {
                { IndexType.InversionEntry, "The index is used to boost query performance" },
                { IndexType.PrimaryKey, "The index is used to uniquely identify each record, and is used as the primary key.  A separate logical key index exists" },
                { IndexType.PrimaryKeyLogicalKey, "The index is used to uniquely identify each record, and is used as both the primary key and the logical key" },
                { IndexType.AlternateKey, "The index can be used to uniquely identify each record, but is not used as the primary key or logical key" },
                { IndexType.AlternateKeyLogicalKey, "The index can be used to uniquely identify each record, and is used as the logical key" }
            };
        }

        #endregion
    }
}
