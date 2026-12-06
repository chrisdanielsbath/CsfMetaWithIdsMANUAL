/****************************
 * SubType.Auto.cs
 ****************************/
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using Newtonsoft.Json;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.Entities
{
    /// <summary>
    /// A specialised sub type of an entity
    /// </summary>
    [DebuggerDisplay("SubType: {SubTypeName}")]
    public partial class SubType
    {

        #region Instance Properties

        /// <summary>
        /// The ID the Sub Type
        /// </summary>
        [Display(Name = "Sub Type Id")]
        public int SubTypeId { get; set; }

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
                return Entity?.ModelId;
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
                return Entity?.Model?.ModelName;
            }
        }

        /// <summary>
        /// The ID of the Entity
        /// </summary>
        [Required]
        [Display(Name = "Entity Id")]
        [JsonIgnore]
        public int EntityId { get; set; }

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
                return Entity?.EntityName;
            }
        }

        /// <summary>
        /// The name of the Sub Type
        /// </summary>
        [Required]
        [Display(Name = "Sub Type Name")]
        [MaxLength(200)]
        public string SubTypeName { get; set; }

        /// <summary>
        /// The sequence number that determines the sort order of the current item within lists or collections
        /// </summary>
        [Required]
        [Display(Name = "Sub Type Seq No")]
        public int SubTypeSeqNo { get; set; }

        /// <summary>
        /// The associated <see cref="Entity" /> object
        /// that is referenced using the <see cref="EntityId" /> property
        /// </summary>
        [JsonIgnore]
        public Entity Entity { get; set; }

        /// <summary>
        /// The set of child <see cref="SubTypeFieldFamily" /> objects
        /// </summary>
        public virtual ICollection<SubTypeFieldFamily> SubTypeFieldFamilies { get; set; }

        #endregion
    }
}
