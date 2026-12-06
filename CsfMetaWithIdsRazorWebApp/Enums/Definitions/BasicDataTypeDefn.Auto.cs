/****************************
 * BasicDataTypeDefn.Auto.cs
 ****************************/
using System.Collections.Generic;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Infrastructure;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Definitions
{
    /// <summary>
    /// Definition providing information about the <see cref="BasicDataType" /> enumeration
    /// </summary>
    public partial class BasicDataTypeDefn
        : EnumProviderBase<BasicDataType>
    {

        #region Constructors
        public BasicDataTypeDefn()
            : base ()
        {
        }

        #endregion

        #region Instance Methods
        protected override void BuildDictionary()
        {
            Dictionary = new Dictionary<BasicDataType, string>
            {
                { BasicDataType.String, "Accepts textual values" },
                { BasicDataType.Integer, "Accepts integer values" },
                { BasicDataType.Decimal, "Accepts decimal values" },
                { BasicDataType.Date, "Accepts datetime values" },
                { BasicDataType.Boolean, "Accepts Boolean values" },
                { BasicDataType.Binary, "Accepts binary values" },
                { BasicDataType.Xml, "Accepts XML values" }
            };
        }

        #endregion
    }
}
