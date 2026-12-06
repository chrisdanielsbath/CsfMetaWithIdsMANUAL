/****************************
 * Enumeration.Auto.cs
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
    /// A constrained vocabulary in which each value conveys a particular meaning
    /// </summary>
    public partial class Enumeration
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the Enumeration
        /// </summary>
        [Display(Name = "Enumeration Id")]
        [JsonIgnore]
        public int? EnumerationId { get; set; }

        /// <summary>
        /// The ID of the Model
        /// </summary>
        [Required]
        [Display(Name = "Model Id")]
        [Enumeration_AkEnumerationModelIdEnumerationName]
        [Enumeration_FkEnumerationModelId]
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
        /// The name of the Enumeration, identifying a set of enumerated values
        /// </summary>
        [Required]
        [Display(Name = "Enumeration Name")]
        [MaxLength(200)]
        [Enumeration_AkEnumerationModelIdEnumerationName]
        public string EnumerationName { get; set; }

        /// <summary>
        /// The description of the Enumeration
        /// </summary>
        [Display(Name = "Enumeration Description")]
        [MaxLength(400)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string EnumerationDescription { get; set; }

        /// <summary>
        /// The ID of the Data Type
        /// </summary>
        [Required]
        [Display(Name = "Data Type Id")]
        [Enumeration_FkEnumerationDataTypeId]
        [JsonIgnore]
        public int? DataTypeId { get; set; }

        /// <summary>
        /// The name of the Data Type
        /// </summary>
        [NotMapped]
        [Display(Name = "Data Type Name")]
        [MaxLength(200)]
        public string DataTypeName
        {
            get
            {
                return DataType?.DataTypeName;
            }
        }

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
        /// The set of child <see cref="EnumerationMember" /> objects
        /// </summary>
        public virtual ICollection<EnumerationMember> EnumeratedValues { get; set; }

        /// <summary>
        /// The set of Derived <see cref="Domain" /> objects
        /// </summary>
        [JsonIgnore]
        public virtual ICollection<Domain> DerivedDomains { get; set; }

        /// <summary>
        /// Returns a string value to represent the unique identifier for the Enumeration
        /// </summary>
        [NotMapped]
        [JsonIgnore]
        public string PkString
        {
            get
            {
                return 
                    EnumerationId.ToString();
            }
        }

        /// <summary>
        /// Returns a string value to represent the Enumeration,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        [NotMapped]
        [JsonIgnore]
        public string ValueString
        {
            get
            {
                return EnumerationName;
            }
        }

        /// <summary>
        /// Returns a string value to represent the unique identifier for The associated <see cref="Model" /> object
        /// that is referenced using the <see cref="ModelId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Model")]
        [NotMapped]
        [Enumeration_FkEnumerationModelId]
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
        [Required]
        [Display(Name = "Data Type")]
        [NotMapped]
        [Enumeration_FkEnumerationDataTypeId]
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
        /// Returns a string value to represent The associated <see cref="Model" /> object
        /// that is referenced using the <see cref="ModelId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Model")]
        [NotMapped]
        [Enumeration_FkEnumerationModelId]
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
        [Required]
        [Display(Name = "Data Type")]
        [NotMapped]
        [Enumeration_FkEnumerationDataTypeId]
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

        #endregion

        #region Instance Methods

        /// <summary>
        /// Returns a string value to represent the Enumeration,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return EnumerationName;
        }

        #endregion
    }
}
