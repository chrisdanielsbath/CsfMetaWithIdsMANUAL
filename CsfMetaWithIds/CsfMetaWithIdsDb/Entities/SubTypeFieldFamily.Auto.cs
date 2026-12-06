/****************************
 * SubTypeFieldFamily.Auto.cs
 ****************************/
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using Newtonsoft.Json;
using CsfMetaWithIds.JsonConverters;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.Entities
{
    /// <summary>
    /// An association between a Sub Type and a Field Family
    /// </summary>
    [JsonConverter(typeof(ScalarJsonConverter), "FieldFamilyId")]
    [DebuggerDisplay("SubTypeFieldFamily: {SubType.SubTypeName + \" \" + FieldFamily.FieldFamilyName}")]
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
        public int SubTypeFieldFamilyId { get; set; }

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
        [JsonIgnore]
        public int SubTypeId { get; set; }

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
        public int FieldFamilyId { get; set; }

        /// <summary>
        /// The name of the Field Family
        /// </summary>
        [NotMapped]
        [Display(Name = "Field Family Name")]
        [MaxLength(200)]
        [JsonIgnore]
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
        public int SubTypeFieldFamilySeqNo { get; set; }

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

        #endregion
    }
}
