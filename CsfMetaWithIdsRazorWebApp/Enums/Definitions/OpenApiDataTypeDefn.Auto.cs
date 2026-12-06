/****************************
 * OpenApiDataTypeDefn.Auto.cs
 ****************************/
using System.Collections.Generic;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Infrastructure;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Definitions
{
    /// <summary>
    /// Definition providing information about the <see cref="OpenApiDataType" /> enumeration
    /// </summary>
    public partial class OpenApiDataTypeDefn
        : EnumProviderBase<OpenApiDataType>
    {

        #region Constructors
        public OpenApiDataTypeDefn()
            : base ()
        {
        }

        #endregion

        #region Instance Methods
        protected override void BuildDictionary()
        {
            Dictionary = new Dictionary<OpenApiDataType, string>
            {
                { OpenApiDataType.String, "Accepts textual values" },
                { OpenApiDataType.Number, "Accepts numeric values" },
                { OpenApiDataType.Integer, "Accepts integer values" },
                { OpenApiDataType.Boolean, "Accepts Boolean values" },
                { OpenApiDataType.Array, "Accepts arrays" },
                { OpenApiDataType.Object, "Accepts objects" }
            };
        }

        #endregion
    }
}
