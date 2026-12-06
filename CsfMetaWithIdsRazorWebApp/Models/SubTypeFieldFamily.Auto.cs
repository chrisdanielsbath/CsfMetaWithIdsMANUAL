/****************************
 * SubTypeFieldFamily.Auto.cs
 ****************************/
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;
using CsfMetaWithIds.JsonConverters;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models
{
    /// <summary>
    /// An association between a Sub Type and a Field Family
    /// </summary>
    [JsonConverter(typeof(ScalarJsonConverter), "FieldFamilyId")]
    public partial class SubTypeFieldFamily
    {

        #region Static Methods

        /// <summary>
        /// Creates a new SubTypeFieldFamily
        /// based on the value of the supplied string
        /// </summary>
        /// <param name="s">A string holding the FieldFamilyId</param>
        /// <returns>the new SubTypeFieldFamily</returns>
        public static SubTypeFieldFamily Parse(string s)
        {
            if (string.IsNullOrWhiteSpace(s))
            {
                throw new ArgumentException("s cannot be null or empty", "s");
            }
            return new SubTypeFieldFamily { FieldFamilyId = int.Parse(s) };
        }

        #endregion

        #region Instance Properties

        /// <summary>
        /// The ID the Sub Type/Field Family combination
        /// </summary>
        [Display(Name = "Sub Type Field Family Id")]
        [JsonIgnore]
        public int? SubTypeFieldFamilyId { get; set; }

        /// <summary>
        /// The ID of the Model
        /// </summary>
        [NotMapped]
        [Display(Name = "Model Id")]
        [JsonIgnore]
        public int? ModelId
        {
            get
            {
                return SubType?.Entity?.ModelId;
            }
        }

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
                return SubType?.Entity?.Model?.ModelName;
            }
        }

        /// <summary>
        /// The ID of the Entity
        /// </summary>
        [NotMapped]
        [Display(Name = "Entity Id")]
        [JsonIgnore]
        public int? EntityId
        {
            get
            {
                return SubType?.EntityId;
            }
        }

        /// <summary>
        /// The name of the Entity
        /// </summary>
        [NotMapped]
        [Display(Name = "Entity Name")]
        [MaxLength(200)]
        [JsonIgnore]
        public string EntityName
        {
            get
            {
                return SubType?.Entity?.EntityName;
            }
        }

        /// <summary>
        /// The ID the Sub Type
        /// </summary>
        [Required]
        [Display(Name = "Sub Type Id")]
        [SubTypeFieldFamily_AkSubTypeFieldFamilySubTypeIdFieldFamilyId]
        [SubTypeFieldFamily_FkSubTypeFieldFamilySubTypeId]
        [JsonIgnore]
        public int? SubTypeId { get; set; }

        /// <summary>
        /// The name of the Sub Type
        /// </summary>
        [NotMapped]
        [Display(Name = "Sub Type Name")]
        [MaxLength(200)]
        [JsonIgnore]
        public string SubTypeName
        {
            get
            {
                return SubType?.SubTypeName;
            }
        }

        /// <summary>
        /// The ID the Field Family
        /// </summary>
        [Required]
        [Display(Name = "Field Family Id")]
        [SubTypeFieldFamily_AkSubTypeFieldFamilySubTypeIdFieldFamilyId]
        [SubTypeFieldFamily_FkSubTypeFieldFamilyFieldFamilyId]
        [JsonIgnore]
        public int? FieldFamilyId { get; set; }

        /// <summary>
        /// The name of the Field Family
        /// </summary>
        [NotMapped]
        [Display(Name = "Field Family Name")]
        [MaxLength(200)]
        public string FieldFamilyName
        {
            get
            {
                return FieldFamily?.FieldFamilyName;
            }
        }

        /// <summary>
        /// The sequence number that determines the sort order of the current item within lists or collections
        /// </summary>
        [Required]
        [Display(Name = "Sub Type Field Family Seq No")]
        [JsonIgnore]
        public int? SubTypeFieldFamilySeqNo { get; set; }

        /// <summary>
        /// The associated <see cref="SubType" /> object
        /// that is referenced using the <see cref="SubTypeId" /> property
        /// </summary>
        [JsonIgnore]
        public SubType SubType { get; set; }

        /// <summary>
        /// The associated <see cref="FieldFamily" /> object
        /// that is referenced using the <see cref="FieldFamilyId" /> property
        /// </summary>
        [JsonIgnore]
        public FieldFamily FieldFamily { get; set; }

        /// <summary>
        /// Returns a string value to represent the unique identifier for the SubTypeFieldFamily
        /// </summary>
        [NotMapped]
        [JsonIgnore]
        public string PkString
        {
            get
            {
                return 
                    SubTypeFieldFamilyId.ToString();
            }
        }

        /// <summary>
        /// Returns a string value to represent the SubTypeFieldFamily,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        [NotMapped]
        [JsonIgnore]
        public string ValueString
        {
            get
            {
                return SubType.SubTypeName + " " + FieldFamily.FieldFamilyName;
            }
        }

        /// <summary>
        /// Returns a string value to represent the unique identifier for The associated <see cref="SubType" /> object
        /// that is referenced using the <see cref="SubTypeId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Sub Type")]
        [NotMapped]
        [SubTypeFieldFamily_FkSubTypeFieldFamilySubTypeId]
        [JsonIgnore]
        public string SubTypeKeyString
        {
            get
            {
                if ((SubTypeId == null))
                {
                    return "";
                }
                else
                {
                    return SubTypeId.ToString();
                }
            }
            set
            {
                if (value == null)
                {
                    SubTypeId = null;
                }
                else
                {
                    SubTypeId = (value == "" ? null : int.Parse(value));
                }
            }
        }

        /// <summary>
        /// Returns a string value to represent the unique identifier for The associated <see cref="FieldFamily" /> object
        /// that is referenced using the <see cref="FieldFamilyId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Field Family")]
        [NotMapped]
        [SubTypeFieldFamily_FkSubTypeFieldFamilyFieldFamilyId]
        [JsonIgnore]
        public string FieldFamilyKeyString
        {
            get
            {
                if ((FieldFamilyId == null))
                {
                    return "";
                }
                else
                {
                    return FieldFamilyId.ToString();
                }
            }
            set
            {
                if (value == null)
                {
                    FieldFamilyId = null;
                }
                else
                {
                    FieldFamilyId = (value == "" ? null : int.Parse(value));
                }
            }
        }

        /// <summary>
        /// Returns a string value to represent The associated <see cref="SubType" /> object
        /// that is referenced using the <see cref="SubTypeId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Sub Type")]
        [NotMapped]
        [SubTypeFieldFamily_FkSubTypeFieldFamilySubTypeId]
        [JsonIgnore]
        public string SubTypeValueString
        {
            get
            {
                if (SubType == null)
                {
                    if (SubTypeKeyString != "")
                    {
                        return "SubType " + SubTypeKeyString;
                    }
                    else
                    {
                        return "";
                    }
                }
                else
                {
                    return SubType.ToString();
                }
            }
        }

        /// <summary>
        /// Returns a string value to represent The associated <see cref="FieldFamily" /> object
        /// that is referenced using the <see cref="FieldFamilyId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Field Family")]
        [NotMapped]
        [SubTypeFieldFamily_FkSubTypeFieldFamilyFieldFamilyId]
        [JsonIgnore]
        public string FieldFamilyValueString
        {
            get
            {
                if (FieldFamily == null)
                {
                    if (FieldFamilyKeyString != "")
                    {
                        return "FieldFamily " + FieldFamilyKeyString;
                    }
                    else
                    {
                        return "";
                    }
                }
                else
                {
                    return FieldFamily.ToString();
                }
            }
        }

        #endregion

        #region Instance Methods

        /// <summary>
        /// Returns a string value to represent the SubTypeFieldFamily,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return SubType.SubTypeName + " " + FieldFamily.FieldFamilyName;
        }

        #endregion
    }
}
