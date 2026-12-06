/****************************
 * ErsDataTypeDefn.Auto.cs
 ****************************/
using System.Collections.Generic;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Infrastructure;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Enums.Definitions
{
    /// <summary>
    /// Definition providing information about the <see cref="ErsDataType" /> enumeration
    /// </summary>
    public partial class ErsDataTypeDefn
        : EnumProviderBase<ErsDataType>
    {

        #region Constructors
        public ErsDataTypeDefn()
            : base ()
        {
        }

        #endregion

        #region Instance Methods
        protected override void BuildDictionary()
        {
            Dictionary = new Dictionary<ErsDataType, string>
            {
                { ErsDataType.BIGINT, "64 bit integer" },
                { ErsDataType.BINARY, "Binary value" },
                { ErsDataType.BIT, "Single bit, 0 or 1" },
                { ErsDataType.CHAR, "Fixed length string of 1 or more characters" },
                { ErsDataType.COUNTER, "Integer" },
                { ErsDataType.DATE, "Date" },
                { ErsDataType.DATETIME, "Date and Time" },
                { ErsDataType.DATETIMEOFFSET, "Date, Time and Timezone" },
                { ErsDataType.DATETIMN, "Date and Time (nullable)" },
                { ErsDataType.DECIMAL, "Decimal" },
                { ErsDataType.DECIMALN, "Decimal (nullable)" },
                { ErsDataType.DOUBLE_PRECISION, "Double precision floating point number" },
                { ErsDataType.FLOAT, "Single precision floating point number" },
                { ErsDataType.FLOATN, "Single precision floating point number (nullable)" },
                { ErsDataType.GEOGRAPHY, "Location on the Earth" },
                { ErsDataType.GEOMETRY, "Location within a flat Euclidean co-ordinate system" },
                { ErsDataType.HIERARCHYID, "Identifier of a node within a hierarchy" },
                { ErsDataType.IMAGE_slash_LONG_BINARY, "Binary Large Object" },
                { ErsDataType.INTEGER, "Integer" },
                { ErsDataType.INTERVAL, "A duration" },
                { ErsDataType.INTN, "Integer (nullable)" },
                { ErsDataType.LONG_VARCHAR, "Long variable-length string of character data" },
                { ErsDataType.MLSLABEL_slash_VARCHAR, "Operating System Label" },
                { ErsDataType.MONEY, "Money" },
                { ErsDataType.MONEYN, "Money (nullable)" },
                { ErsDataType.NCHAR, "Fixed length string of 1 or more Unicode characters" },
                { ErsDataType.NTEXT_slash_LONG_NVARCHAR, "Text (Unicode)" },
                { ErsDataType.NUMERIC, "Numeric" },
                { ErsDataType.NUMERICN, "Numeric (nullable)" },
                { ErsDataType.NVARCHAR, "Variable length string of Unicode characters" },
                { ErsDataType.PICTURE, "Picture" },
                { ErsDataType.REAL_slash_SMALLFLOAT, "Floating point number" },
                { ErsDataType.ROWID_slash_VARCHAR, "ROWID" },
                { ErsDataType.ROWVERSION, "ROWVERSION" },
                { ErsDataType.SERIAL_slash_INTEGER, "Serial/Integer" },
                { ErsDataType.SMALLDATETIME, "Date and Time" },
                { ErsDataType.SMALLINT, "16 bit integer" },
                { ErsDataType.SMALLMONEY, "Money" },
                { ErsDataType.TEXT, "Text" },
                { ErsDataType.TIME_slash_DATETIME, "Date and Time" },
                { ErsDataType.TIMESTAMP_slash_DATE, "Timestamp" },
                { ErsDataType.TINYINT, "8 bit integer" },
                { ErsDataType.UNIQUEID, "Unique Identifier" },
                { ErsDataType.VARBINARY_slash_BLOB, "Binary Large Object" },
                { ErsDataType.VARCHAR, "Variable length string of characters" },
                { ErsDataType.VARIANT, "Variant" },
                { ErsDataType.XML, "XML" }
            };
        }

        #endregion
    }
}
