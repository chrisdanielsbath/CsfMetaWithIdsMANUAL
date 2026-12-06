/****************************
 * SelectorTypeDefn.Auto.cs
 ****************************/
using System.Collections.Generic;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Infrastructure;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Definitions
{
    /// <summary>
    /// Definition providing information about the <see cref="SelectorType" /> enumeration
    /// </summary>
    public partial class SelectorTypeDefn
        : EnumProviderBase<SelectorType>
    {

        #region Constructors
        public SelectorTypeDefn()
            : base ()
        {
        }

        #endregion

        #region Instance Methods
        protected override void BuildDictionary()
        {
            Dictionary = new Dictionary<SelectorType, string>
            {
                { SelectorType.Dropdown, "A dropdown list should be rendered" },
                { SelectorType.Searchable, "A searchable text box should be rendered" }
            };
        }

        #endregion
    }
}
