/****************************
 * EnumerationMember.Auto.cs
 ****************************/
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using Newtonsoft.Json;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.Entities
{
    /// <summary>
    /// An item within a constrained vocabulary
    /// </summary>
    [DebuggerDisplay("EnumerationMember: {EnumeratedValue}")]
    public partial class EnumerationMember
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the EnumerationMember
        /// </summary>
        [Display(Name = "Enumeration Member Id")]
        public int EnumerationMemberId { get; set; }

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
                return Enumeration?.ModelId;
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
                return Enumeration?.Model?.ModelName;
            }
        }

        /// <summary>
        /// The ID of the Data Type
        /// </summary>
        [NotMapped]
        [Display(Name = "Data Type Id")]
        [JsonIgnore]
        public int? DataTypeId
        {
            get
            {
                return Enumeration?.DataTypeId;
            }
        }

        /// <summary>
        /// The name of the Data Type
        /// </summary>
        [NotMapped]
        [Display(Name = "Data Type Name")]
        [MaxLength(200)]
        [JsonIgnore]
        public string DataTypeName
        {
            get
            {
                return Enumeration?.DataType?.DataTypeName;
            }
        }

        /// <summary>
        /// The ID of the Enumeration
        /// </summary>
        [Required]
        [Display(Name = "Enumeration Id")]
        [JsonIgnore]
        public int EnumerationId { get; set; }

        /// <summary>
        /// The name of the Enumeration, identifying a set of enumerated values
        /// </summary>
        [NotMapped]
        [Display(Name = "Enumeration Name")]
        [MaxLength(200)]
        [JsonIgnore]
        public string EnumerationName
        {
            get
            {
                return Enumeration?.EnumerationName;
            }
        }

        /// <summary>
        /// The selected value from the Enumeration, conveying a particular meaning
        /// </summary>
        [Required]
        [Display(Name = "Enumerated Value")]
        [MaxLength(200)]
        public string EnumeratedValue { get; set; }

        /// <summary>
        /// The description of the Enumerated Value
        /// </summary>
        [Display(Name = "Enumerated Value Description")]
        [MaxLength(400)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string EnumeratedValueDescription { get; set; }

        /// <summary>
        /// The associated <see cref="Enumeration" /> object
        /// that is referenced using the <see cref="EnumerationId" /> property
        /// </summary>
        [JsonIgnore]
        public Enumeration Enumeration { get; set; }

        #endregion
    }
}
