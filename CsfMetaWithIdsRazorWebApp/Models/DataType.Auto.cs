/****************************
 * DataType.Auto.cs
 ****************************/
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models
{
    /// <summary>
    /// A basic data type that determines the type of values a scalar variable may take
    /// </summary>
    public partial class DataType
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the Data Type
        /// </summary>
        [Display(Name = "Data Type Id")]
        [JsonIgnore]
        public int? DataTypeId { get; set; }

        /// <summary>
        /// The ID of the Model
        /// </summary>
        [Required]
        [Display(Name = "Model Id")]
        [DataType_AkDataTypeModelIdDataTypeName]
        [DataType_FkDataTypeModelId]
        [JsonIgnore]
        public int? ModelId { get; set; }

        /// <summary>
        /// The name of the model
        /// </summary>
        [NotMapped]
        [Display(Name = "Model Name")]
        [MaxLength(200)]
        [JsonIgnore]
        public string ModelName
        {
            get
            {
                return Model?.ModelName;
            }
        }

        /// <summary>
        /// The name of the Data Type
        /// </summary>
        [Required]
        [Display(Name = "Data Type Name")]
        [MaxLength(200)]
        [DataType_AkDataTypeModelIdDataTypeName]
        public string DataTypeName { get; set; }

        /// <summary>
        /// The name of the corresponding SQL Server data type
        /// </summary>
        [Display(Name = "Sql Server Data Type")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SqlServerDataType { get; set; }

        /// <summary>
        /// The name of the corresponding Oracle data type
        /// </summary>
        [Display(Name = "Oracle Data Type")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string OracleDataType { get; set; }

        /// <summary>
        /// The name of the corresponding MySql data type
        /// </summary>
        [Display(Name = "My Sql Data Type")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string MySqlDataType { get; set; }

        /// <summary>
        /// The name of the corresponding Mongo DB data type
        /// </summary>
        [Display(Name = "Mongo Db Data Type")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string MongoDbDataType { get; set; }

        /// <summary>
        /// The name of the corresponding .NET data type
        /// </summary>
        [Display(Name = "Dot Net Data Type")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DotNetDataType { get; set; }

        /// <summary>
        /// The name of the corresponding Java data type
        /// </summary>
        [Display(Name = "Java Data Type")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string JavaDataType { get; set; }

        /// <summary>
        /// The name of the corresponding XML data type
        /// </summary>
        [Display(Name = "Xml Data Type")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string XmlDataType { get; set; }

        /// <summary>
        /// The string representation of an appropriate example value
        /// </summary>
        [Display(Name = "Example Value As String")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ExampleValueAsString { get; set; }

        /// <summary>
        /// The name of the corresponding JSON data type
        /// </summary>
        [Display(Name = "Json Data Type")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public JsonDataType? JsonDataType { get; set; }

        /// <summary>
        /// The name of the corresponding JSON format
        /// </summary>
        [Display(Name = "Json Format")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string JsonFormat { get; set; }

        /// <summary>
        /// The name of the corresponding OpenAPI data type
        /// </summary>
        [Display(Name = "Open Api Data Type")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public OpenApiDataType? OpenApiDataType { get; set; }

        /// <summary>
        /// The name of the corresponding OpenAPI format
        /// </summary>
        [Display(Name = "Open Api Format")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string OpenApiFormat { get; set; }

        /// <summary>
        /// The name of the corresponding ER/Studio data type
        /// </summary>
        [Display(Name = "Ers Data Type")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ErsDataType? ErsDataType { get; set; }

        /// <summary>
        /// The logical data type
        /// </summary>
        [Display(Name = "Basic Data Type")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public BasicDataType? BasicDataType { get; set; }

        /// <summary>
        /// The minimum permissible length of a string value, in characters
        /// </summary>
        [Display(Name = "Min Length")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? MinLength { get; set; }

        /// <summary>
        /// The maximum permissible length of a string value, in characters
        /// </summary>
        [Display(Name = "Max Length")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? MaxLength { get; set; }

        /// <summary>
        /// The minimum permissible numeric value
        /// </summary>
        [Display(Name = "Min Value")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public decimal? MinValue { get; set; }

        /// <summary>
        /// The maximum permissible numeric value
        /// </summary>
        [Display(Name = "Max Value")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public decimal? MaxValue { get; set; }

        /// <summary>
        /// The maximum number of digits permitted
        /// </summary>
        [Display(Name = "Total Digits")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? TotalDigits { get; set; }

        /// <summary>
        /// The maximum number of decimal places permitted
        /// </summary>
        [Display(Name = "Decimal Places")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? DecimalPlaces { get; set; }

        /// <summary>
        /// The maximum number of decimal places permitted when representing fractions of a second
        /// </summary>
        [Display(Name = "Date Precision")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? DatePrecision { get; set; }

        /// <summary>
        /// Reflects whether the data type is one which can have a length limit
        /// </summary>
        [Display(Name = "Has Length")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? HasLength { get; set; }

        /// <summary>
        /// Reflects whether the data type is one which can have a limit on the number of digits
        /// </summary>
        [Display(Name = "Has Total Digits")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? HasTotalDigits { get; set; }

        /// <summary>
        /// Reflects whether the data type is one which can have a limit on the number of decimal places
        /// </summary>
        [Display(Name = "Has Decimal Places")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? HasDecimalPlaces { get; set; }

        /// <summary>
        /// Reflects whether the data type is one which can be used as an identity
        /// </summary>
        [Display(Name = "Has Identity")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? HasIdentity { get; set; }

        /// <summary>
        /// Reflects whether the data type is one which supports a date precision
        /// </summary>
        [Display(Name = "Has Date Precision")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? HasDatePrecision { get; set; }

        /// <summary>
        /// The associated <see cref="Model" /> object
        /// that is referenced using the <see cref="ModelId" /> property
        /// </summary>
        [JsonIgnore]
        public Model Model { get; set; }

        /// <summary>
        /// The set of child <see cref="Domain" /> objects
        /// </summary>
        [JsonIgnore]
        public virtual ICollection<Domain> Domains { get; set; }

        /// <summary>
        /// The set of child <see cref="Enumeration" /> objects
        /// </summary>
        [JsonIgnore]
        public virtual ICollection<Enumeration> Enumerations { get; set; }

        /// <summary>
        /// Returns a string value to represent the unique identifier for the DataType
        /// </summary>
        [NotMapped]
        [JsonIgnore]
        public string PkString
        {
            get
            {
                return 
                    DataTypeId.ToString();
            }
        }

        /// <summary>
        /// Returns a string value to represent the DataType,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        [NotMapped]
        [JsonIgnore]
        public string ValueString
        {
            get
            {
                return DataTypeName;
            }
        }

        /// <summary>
        /// Returns a string value to represent the unique identifier for The associated <see cref="Model" /> object
        /// that is referenced using the <see cref="ModelId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Model")]
        [NotMapped]
        [DataType_FkDataTypeModelId]
        [JsonIgnore]
        public string ModelKeyString
        {
            get
            {
                if ((ModelId == null))
                {
                    return "";
                }
                else
                {
                    return ModelId.ToString();
                }
            }
            set
            {
                if (value == null)
                {
                    ModelId = null;
                }
                else
                {
                    ModelId = (value == "" ? null : int.Parse(value));
                }
            }
        }

        /// <summary>
        /// Returns a string value to represent The associated <see cref="Model" /> object
        /// that is referenced using the <see cref="ModelId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Model")]
        [NotMapped]
        [DataType_FkDataTypeModelId]
        [JsonIgnore]
        public string ModelValueString
        {
            get
            {
                if (Model == null)
                {
                    if (ModelKeyString != "")
                    {
                        return "Model " + ModelKeyString;
                    }
                    else
                    {
                        return "";
                    }
                }
                else
                {
                    return Model.ToString();
                }
            }
        }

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

        #endregion
    }
}
