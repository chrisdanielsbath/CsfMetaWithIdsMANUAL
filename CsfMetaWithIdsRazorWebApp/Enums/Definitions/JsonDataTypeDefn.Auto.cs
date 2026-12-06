/****************************
 * JsonDataTypeDefn.Auto.cs
 ****************************/
using System.Collections.Generic;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Infrastructure;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Definitions
{
    /// <summary>
    /// Definition providing information about the <see cref="JsonDataType" /> enumeration
    /// </summary>
    public partial class JsonDataTypeDefn
        : EnumProviderBase<JsonDataType>
    {

        #region Constructors
        public JsonDataTypeDefn()
            : base ()
        {
        }

        #endregion

        #region Instance Methods
        protected override void BuildDictionary()
        {
            Dictionary = new Dictionary<JsonDataType, string>
            {
                { JsonDataType.String, "Accepts textual values" },
                { JsonDataType.Number, "Accepts numeric values" },
                { JsonDataType.Object, "Accepts objects" },
                { JsonDataType.Array, "Accepts arrays" },
                { JsonDataType.Boolean, "Accepts Boolean values" },
                { JsonDataType.Null, "Accepts the value null" }
            };
        }

        #endregion
    }
}
