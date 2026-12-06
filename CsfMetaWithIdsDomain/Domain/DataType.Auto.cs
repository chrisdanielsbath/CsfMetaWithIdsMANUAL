/****************************
 * DataType.Auto.cs
 ****************************/
using System;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using CsfMetaWithIds.DomainRegistryClasses;

namespace CsfMetaWithIds.Domain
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
        /// The name of the model
        /// NOTE: This is a reference (or partial reference) to the entity that is normally present as the parent within the DOM.
        /// A nullable data type has been chosen, with the intention that:
        /// a) the property value should be set to null and omitted from any message in which the current entity is nested within that parent entity.
        /// b) the property value should be set to a value and included in any message in which the current entity appears elsewhere in the DOM.
        /// </summary>
        [JsonIgnore]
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
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string SqlServerDataType { get; set; }

        /// <summary>
        /// The name of the corresponding Oracle data type
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string OracleDataType { get; set; }

        /// <summary>
        /// The name of the corresponding MySql data type
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string MySqlDataType { get; set; }

        /// <summary>
        /// The name of the corresponding Mongo DB data type
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string MongoDbDataType { get; set; }

        /// <summary>
        /// The name of the corresponding .NET data type
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string DotNetDataType { get; set; }

        /// <summary>
        /// The name of the corresponding Java data type
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string JavaDataType { get; set; }

        /// <summary>
        /// The name of the corresponding XML data type
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string XmlDataType { get; set; }

        /// <summary>
        /// The string representation of an appropriate example value
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string ExampleValueAsString { get; set; }

        /// <summary>
        /// The name of the corresponding JSON data type
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string JsonDataType { get; set; }

        /// <summary>
        /// The name of the corresponding JSON format
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string JsonFormat { get; set; }

        /// <summary>
        /// The name of the corresponding OpenAPI data type
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string OpenApiDataType { get; set; }

        /// <summary>
        /// The name of the corresponding OpenAPI format
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string OpenApiFormat { get; set; }

        /// <summary>
        /// The name of the corresponding ER/Studio data type
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string ErsDataType { get; set; }

        /// <summary>
        /// The logical data type
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string BasicDataType { get; set; }

        /// <summary>
        /// The minimum permissible length of a string value, in characters
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public int? MinLength { get; set; }

        /// <summary>
        /// The maximum permissible length of a string value, in characters
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public int? MaxLength { get; set; }

        /// <summary>
        /// The minimum permissible numeric value
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public decimal? MinValue { get; set; }

        /// <summary>
        /// The maximum permissible numeric value
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public decimal? MaxValue { get; set; }

        /// <summary>
        /// The maximum number of digits permitted
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public int? TotalDigits { get; set; }

        /// <summary>
        /// The maximum number of decimal places permitted
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public int? DecimalPlaces { get; set; }

        /// <summary>
        /// The maximum number of decimal places permitted when representing fractions of a second
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public int? DatePrecision { get; set; }

        /// <summary>
        /// Reflects whether the data type is one which can have a length limit
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public bool? HasLength { get; set; }

        /// <summary>
        /// Reflects whether the data type is one which can have a limit on the number of digits
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public bool? HasTotalDigits { get; set; }

        /// <summary>
        /// Reflects whether the data type is one which can have a limit on the number of decimal places
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public bool? HasDecimalPlaces { get; set; }

        /// <summary>
        /// Reflects whether the data type is one which can be used as an identity
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public bool? HasIdentity { get; set; }

        /// <summary>
        /// Reflects whether the data type is one which supports a date precision
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public bool? HasDatePrecision { get; set; }

        #endregion

        #region Instance Methods

        /// <summary>
        /// Returns a string value to represent the DataType,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return DataTypeName;
        }

        /// <summary>
        /// Links the DataType to the parent Model and recurses in order to link up child objects similarly
        /// </summary>
        /// <param name="model"></param>
        public void Fixup(Model model)
        {
            Model = model;
            ModelRegistry = model.ModelRegistry;
        }

        #endregion

        #region Navigation Properties

        /// <summary>
        /// The registry that manages the child objects owned by the Model
        /// </summary>
        internal ModelRegistry ModelRegistry { get; private set; }

        /// <summary>
        /// The associated <see cref="Model" /> object
        /// </summary>
        [JsonIgnore]
        public Model Model { get; private set; }

        /// <summary>
        /// The set of child <see cref="Domain" /> objects
        /// </summary>
        [JsonIgnore]
        public IImmutableList<Domain> Domains => ModelRegistry
            .GetDomainsByDataTypeName(DataTypeName);

        /// <summary>
        /// The set of child <see cref="Enumeration" /> objects
        /// </summary>
        [JsonIgnore]
        public IImmutableList<Enumeration> Enumerations => ModelRegistry
            .GetEnumerationsByDataTypeName(DataTypeName);

        #endregion
    }
}
