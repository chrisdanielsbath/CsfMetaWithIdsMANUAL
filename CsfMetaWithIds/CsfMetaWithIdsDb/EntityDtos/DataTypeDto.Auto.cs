/****************************
 * DataTypeDto.Auto.cs
 ****************************/
using System;
using System.Runtime.Serialization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EntityDtos
{
    /// <summary>
    /// A basic data type that determines the type of values a scalar variable may take
    /// </summary>
    [DataContract]
    public partial class DataTypeDto
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the Data Type
        /// NOTE: This is a persistence-only identifier.
        /// A nullable data type has been chosen, with the intention that the property value should be omitted
        /// when calling 'create' methods.
        /// </summary>
        [DataMember]
        public int? DataTypeId { get; set; }

        /// <summary>
        /// The ID of the Model
        /// </summary>
        [DataMember]
        public int ModelId { get; set; }

        /// <summary>
        /// The name of the Data Type
        /// </summary>
        [DataMember]
        public string DataTypeName { get; set; }

        /// <summary>
        /// The name of the corresponding SQL Server data type
        /// </summary>
        [DataMember]
        public string SqlServerDataType { get; set; }

        /// <summary>
        /// The name of the corresponding Oracle data type
        /// </summary>
        [DataMember]
        public string OracleDataType { get; set; }

        /// <summary>
        /// The name of the corresponding MySql data type
        /// </summary>
        [DataMember]
        public string MySqlDataType { get; set; }

        /// <summary>
        /// The name of the corresponding Mongo DB data type
        /// </summary>
        [DataMember]
        public string MongoDbDataType { get; set; }

        /// <summary>
        /// The name of the corresponding .NET data type
        /// </summary>
        [DataMember]
        public string DotNetDataType { get; set; }

        /// <summary>
        /// The name of the corresponding Java data type
        /// </summary>
        [DataMember]
        public string JavaDataType { get; set; }

        /// <summary>
        /// The name of the corresponding XML data type
        /// </summary>
        [DataMember]
        public string XmlDataType { get; set; }

        /// <summary>
        /// The string representation of an appropriate example value
        /// </summary>
        [DataMember]
        public string ExampleValueAsString { get; set; }

        /// <summary>
        /// The name of the corresponding JSON data type
        /// </summary>
        [DataMember]
        public string JsonDataType { get; set; }

        /// <summary>
        /// The name of the corresponding JSON format
        /// </summary>
        [DataMember]
        public string JsonFormat { get; set; }

        /// <summary>
        /// The name of the corresponding OpenAPI data type
        /// </summary>
        [DataMember]
        public string OpenApiDataType { get; set; }

        /// <summary>
        /// The name of the corresponding OpenAPI format
        /// </summary>
        [DataMember]
        public string OpenApiFormat { get; set; }

        /// <summary>
        /// The name of the corresponding ER/Studio data type
        /// </summary>
        [DataMember]
        public string ErsDataType { get; set; }

        /// <summary>
        /// The logical data type
        /// </summary>
        [DataMember]
        public string BasicDataType { get; set; }

        /// <summary>
        /// The minimum permissible length of a string value, in characters
        /// </summary>
        [DataMember]
        public int? MinLength { get; set; }

        /// <summary>
        /// The maximum permissible length of a string value, in characters
        /// </summary>
        [DataMember]
        public int? MaxLength { get; set; }

        /// <summary>
        /// The minimum permissible numeric value
        /// </summary>
        [DataMember]
        public decimal? MinValue { get; set; }

        /// <summary>
        /// The maximum permissible numeric value
        /// </summary>
        [DataMember]
        public decimal? MaxValue { get; set; }

        /// <summary>
        /// The maximum number of digits permitted
        /// </summary>
        [DataMember]
        public int? TotalDigits { get; set; }

        /// <summary>
        /// The maximum number of decimal places permitted
        /// </summary>
        [DataMember]
        public int? DecimalPlaces { get; set; }

        /// <summary>
        /// The maximum number of decimal places permitted when representing fractions of a second
        /// </summary>
        [DataMember]
        public int? DatePrecision { get; set; }

        /// <summary>
        /// Reflects whether the data type is one which can have a length limit
        /// </summary>
        [DataMember]
        public bool? HasLength { get; set; }

        /// <summary>
        /// Reflects whether the data type is one which can have a limit on the number of digits
        /// </summary>
        [DataMember]
        public bool? HasTotalDigits { get; set; }

        /// <summary>
        /// Reflects whether the data type is one which can have a limit on the number of decimal places
        /// </summary>
        [DataMember]
        public bool? HasDecimalPlaces { get; set; }

        /// <summary>
        /// Reflects whether the data type is one which can be used as an identity
        /// </summary>
        [DataMember]
        public bool? HasIdentity { get; set; }

        /// <summary>
        /// Reflects whether the data type is one which supports a date precision
        /// </summary>
        [DataMember]
        public bool? HasDatePrecision { get; set; }

        /// <summary>
        /// The associated <see cref="ModelLiteDto" /> object
        /// </summary>
        [DataMember]
        public ModelLiteDto Model { get; set; }

        #endregion
    }
}
