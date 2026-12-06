/****************************
 * DomainTypeDefn.Auto.cs
 ****************************/
using System.Collections.Generic;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Infrastructure;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Definitions
{
    /// <summary>
    /// Definition providing information about the <see cref="DomainType" /> enumeration
    /// </summary>
    public partial class DomainTypeDefn
        : EnumProviderBase<DomainType>
    {

        #region Constructors
        public DomainTypeDefn()
            : base ()
        {
        }

        #endregion

        #region Instance Methods
        protected override void BuildDictionary()
        {
            Dictionary = new Dictionary<DomainType, string>
            {
                { DomainType.Basic, "The domain is a Basic domain, corresponding to a regular data type" },
                { DomainType.Enumeration, "The domain only accepts values from a constrained vocabulary (aka an Enumeration)" },
                { DomainType.Restriction, "The domain only accepts values that meet specific criteria, e.g. in terms of size and range" }
            };
        }

        #endregion
    }
}
