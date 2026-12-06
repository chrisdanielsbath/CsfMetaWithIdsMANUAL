/****************************
 * Domain.Auto.cs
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
    /// A specialised data type that determines the type of values a scalar variable may take
    /// </summary>
    public partial class Domain
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the Domain
        /// </summary>
        [Display(Name = "Domain Id")]
        [JsonIgnore]
        public int? DomainId { get; set; }

        /// <summary>
        /// The ID of the Model
        /// </summary>
        [Required]
        [Display(Name = "Model Id")]
        [Domain_AkDomainModelIdDomainName]
        [Domain_FkDomainModelId]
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
        /// The name of the Domain
        /// </summary>
        [Required]
        [Display(Name = "Domain Name")]
        [MaxLength(200)]
        [Domain_AkDomainModelIdDomainName]
        public string DomainName { get; set; }

        /// <summary>
        /// The type of domain.  This can be a) a Basic domain, b) a domain corresponding to an Enumeration or, c) a domain that is based on another domain, placing Restrictions upon the allowable values
        /// </summary>
        [Display(Name = "Domain Type")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public DomainType? DomainType { get; set; }

        /// <summary>
        /// The default description to be assigned to fields within this domain
        /// </summary>
        [Display(Name = "Domain Description")]
        [MaxLength(400)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DomainDescription { get; set; }

        /// <summary>
        /// The ID of the Data Type
        /// </summary>
        [Display(Name = "Data Type Id")]
        [Domain_FkDomainDataTypeId]
        [JsonIgnore]
        public int? DataTypeId { get; set; }

        /// <summary>
        /// The name of the Data Type
        /// </summary>
        [NotMapped]
        [Display(Name = "Data Type Name")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DataTypeName
        {
            get
            {
                return DataType?.DataTypeName;
            }
        }

        /// <summary>
        /// The ID of the Enumeration
        /// </summary>
        [Display(Name = "Enumeration Id")]
        [Domain_FkDomainEnumerationId]
        [JsonIgnore]
        public int? EnumerationId { get; set; }

        /// <summary>
        /// The name of the Enumeration, identifying a set of enumerated values
        /// </summary>
        [NotMapped]
        [Display(Name = "Enumeration Name")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string EnumerationName
        {
            get
            {
                return Enumeration?.EnumerationName;
            }
        }

        /// <summary>
        /// The ID of the Domain on which the present Domain is based
        /// </summary>
        [Display(Name = "Based On Domain Id")]
        [Domain_FkDomainBasedOnDomainId]
        [JsonIgnore]
        public int? BasedOnDomainId { get; set; }

        /// <summary>
        /// The name of the Domain on which the present Domain is based
        /// </summary>
        [NotMapped]
        [Display(Name = "Based On Domain Name")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string BasedOnDomainName
        {
            get
            {
                return BasedOnDomain?.DomainName;
            }
        }

        /// <summary>
        /// The string representation of an appropriate example value
        /// </summary>
        [Display(Name = "Example Value As String")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ExampleValueAsString { get; set; }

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
        /// The associated <see cref="Model" /> object
        /// that is referenced using the <see cref="ModelId" /> property
        /// </summary>
        [JsonIgnore]
        public Model Model { get; set; }

        /// <summary>
        /// The associated <see cref="DataType" /> object
        /// that is referenced using the <see cref="DataTypeId" /> property
        /// </summary>
        [JsonIgnore]
        public DataType DataType { get; set; }

        /// <summary>
        /// The associated <see cref="Enumeration" /> object
        /// that is referenced using the <see cref="EnumerationId" /> property
        /// </summary>
        [JsonIgnore]
        public Enumeration Enumeration { get; set; }

        /// <summary>
        /// The BasedOn <see cref="Domain" /> object
        /// that is referenced using the <see cref="BasedOnDomainId" /> property
        /// </summary>
        [JsonIgnore]
        public Domain BasedOnDomain { get; set; }

        /// <summary>
        /// The set of Derived <see cref="Domain" /> objects
        /// </summary>
        [JsonIgnore]
        public virtual ICollection<Domain> DerivedDomains { get; set; }

        /// <summary>
        /// The set of Derived <see cref="Field" /> objects
        /// </summary>
        [JsonIgnore]
        public virtual ICollection<Field> DerivedFields { get; set; }

        /// <summary>
        /// Returns a string value to represent the unique identifier for the Domain
        /// </summary>
        [NotMapped]
        [JsonIgnore]
        public string PkString
        {
            get
            {
                return 
                    DomainId.ToString();
            }
        }

        /// <summary>
        /// Returns a string value to represent the Domain,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        [NotMapped]
        [JsonIgnore]
        public string ValueString
        {
            get
            {
                return DomainName;
            }
        }

        /// <summary>
        /// Returns a string value to represent the unique identifier for The associated <see cref="Model" /> object
        /// that is referenced using the <see cref="ModelId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Model")]
        [NotMapped]
        [Domain_FkDomainModelId]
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
        /// Returns a string value to represent the unique identifier for The associated <see cref="DataType" /> object
        /// that is referenced using the <see cref="DataTypeId" /> property
        /// </summary>
        [Display(Name = "Data Type")]
        [NotMapped]
        [Domain_FkDomainDataTypeId]
        [JsonIgnore]
        public string DataTypeKeyString
        {
            get
            {
                if ((DataTypeId == null))
                {
                    return "";
                }
                else
                {
                    return DataTypeId.ToString();
                }
            }
            set
            {
                if (value == null)
                {
                    DataTypeId = null;
                }
                else
                {
                    DataTypeId = (value == "" ? null : int.Parse(value));
                }
            }
        }

        /// <summary>
        /// Returns a string value to represent the unique identifier for The associated <see cref="Enumeration" /> object
        /// that is referenced using the <see cref="EnumerationId" /> property
        /// </summary>
        [Display(Name = "Enumeration")]
        [NotMapped]
        [Domain_FkDomainEnumerationId]
        [JsonIgnore]
        public string EnumerationKeyString
        {
            get
            {
                if ((EnumerationId == null))
                {
                    return "";
                }
                else
                {
                    return EnumerationId.ToString();
                }
            }
            set
            {
                if (value == null)
                {
                    EnumerationId = null;
                }
                else
                {
                    EnumerationId = (value == "" ? null : int.Parse(value));
                }
            }
        }

        /// <summary>
        /// Returns a string value to represent the unique identifier for The BasedOn <see cref="Domain" /> object
        /// that is referenced using the <see cref="BasedOnDomainId" /> property
        /// </summary>
        [Display(Name = "Based On Domain")]
        [NotMapped]
        [Domain_FkDomainBasedOnDomainId]
        [JsonIgnore]
        public string BasedOnDomainKeyString
        {
            get
            {
                if ((BasedOnDomainId == null))
                {
                    return "";
                }
                else
                {
                    return BasedOnDomainId.ToString();
                }
            }
            set
            {
                if (value == null)
                {
                    BasedOnDomainId = null;
                }
                else
                {
                    BasedOnDomainId = (value == "" ? null : int.Parse(value));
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
        [Domain_FkDomainModelId]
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

        /// <summary>
        /// Returns a string value to represent The associated <see cref="DataType" /> object
        /// that is referenced using the <see cref="DataTypeId" /> property
        /// </summary>
        [Display(Name = "Data Type")]
        [NotMapped]
        [Domain_FkDomainDataTypeId]
        [JsonIgnore]
        public string DataTypeValueString
        {
            get
            {
                if (DataType == null)
                {
                    if (DataTypeKeyString != "")
                    {
                        return "DataType " + DataTypeKeyString;
                    }
                    else
                    {
                        return "";
                    }
                }
                else
                {
                    return DataType.ToString();
                }
            }
        }

        /// <summary>
        /// Returns a string value to represent The associated <see cref="Enumeration" /> object
        /// that is referenced using the <see cref="EnumerationId" /> property
        /// </summary>
        [Display(Name = "Enumeration")]
        [NotMapped]
        [Domain_FkDomainEnumerationId]
        [JsonIgnore]
        public string EnumerationValueString
        {
            get
            {
                if (Enumeration == null)
                {
                    if (EnumerationKeyString != "")
                    {
                        return "Enumeration " + EnumerationKeyString;
                    }
                    else
                    {
                        return "";
                    }
                }
                else
                {
                    return Enumeration.ToString();
                }
            }
        }

        /// <summary>
        /// Returns a string value to represent The BasedOn <see cref="Domain" /> object
        /// that is referenced using the <see cref="BasedOnDomainId" /> property
        /// </summary>
        [Display(Name = "Based On Domain")]
        [NotMapped]
        [Domain_FkDomainBasedOnDomainId]
        [JsonIgnore]
        public string BasedOnDomainValueString
        {
            get
            {
                if (BasedOnDomain == null)
                {
                    if (BasedOnDomainKeyString != "")
                    {
                        return "Domain " + BasedOnDomainKeyString;
                    }
                    else
                    {
                        return "";
                    }
                }
                else
                {
                    return BasedOnDomain.ToString();
                }
            }
        }

        #endregion

        #region Instance Methods

        /// <summary>
        /// Returns a string value to represent the Domain,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return DomainName;
        }

        #endregion
    }
}
