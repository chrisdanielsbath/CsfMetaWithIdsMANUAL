/****************************
 * DataType.Auto.cs
 ****************************/
using System;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace CsfMetaWithIds.Blueprint
{
    /// <summary>
    /// A basic data type that determines the type of values a scalar variable may take
    /// </summary>
    [DataContract]
    [DebuggerDisplay("DataType: {DataTypeName}")]
    public partial class DataType
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the Data Type
        /// NOTE: This is a persistence-only identifier.
        /// A nullable data type has been chosen, with the intention that the property value should be omitted
        /// when calling 'create' methods, and wherever the underlying store does not require identifiers for nested objects.
        /// </summary>
        [DataMember]
        public int? DataTypeId { get; set; }

        /// <summary>
        /// The ID of the Model
        /// NOTE: This is a reference (or partial reference) to the entity that is normally present as the parent within the DOM.
        /// A nullable data type has been chosen, with the intention that:
        /// a) the property value should be set to null and omitted from any message in which the current entity is nested within that parent entity.
        /// b) the property value should be set to a value and included in any message in which the current entity appears elsewhere in the DOM.
        /// </summary>
        [DataMember]
        public int? ModelId { get; set; }

        /// <summary>
        /// The name of the model
        /// </summary>
        [DataMember]
        public string ModelName { get; set; }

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

        #endregion
    }
}
