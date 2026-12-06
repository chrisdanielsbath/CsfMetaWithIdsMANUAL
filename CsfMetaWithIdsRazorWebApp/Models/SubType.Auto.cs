/****************************
 * SubType.Auto.cs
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
    /// A specialised sub type of an entity
    /// </summary>
    public partial class SubType
    {

        #region Instance Properties

        /// <summary>
        /// The ID the Sub Type
        /// </summary>
        [Display(Name = "Sub Type Id")]
        [JsonIgnore]
        public int? SubTypeId { get; set; }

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
        [SubType_AkSubTypeEntityIdSubTypeName]
        [SubType_FkSubTypeEntityId]
        [JsonIgnore]
        public int? EntityId { get; set; }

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
        [SubType_AkSubTypeEntityIdSubTypeName]
        public string SubTypeName { get; set; }

        /// <summary>
        /// The sequence number that determines the sort order of the current item within lists or collections
        /// </summary>
        [Required]
        [Display(Name = "Sub Type Seq No")]
        public int? SubTypeSeqNo { get; set; }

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

        /// <summary>
        /// Returns a string value to represent the unique identifier for the SubType
        /// </summary>
        [NotMapped]
        [JsonIgnore]
        public string PkString
        {
            get
            {
                return 
                    SubTypeId.ToString();
            }
        }

        /// <summary>
        /// Returns a string value to represent the SubType,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        [NotMapped]
        [JsonIgnore]
        public string ValueString
        {
            get
            {
                return SubTypeName;
            }
        }

        /// <summary>
        /// Returns a string value to represent the unique identifier for The associated <see cref="Entity" /> object
        /// that is referenced using the <see cref="EntityId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Entity")]
        [NotMapped]
        [SubType_FkSubTypeEntityId]
        [JsonIgnore]
        public string EntityKeyString
        {
            get
            {
                if ((EntityId == null))
                {
                    return "";
                }
                else
                {
                    return EntityId.ToString();
                }
            }
            set
            {
                if (value == null)
                {
                    EntityId = null;
                }
                else
                {
                    EntityId = (value == "" ? null : int.Parse(value));
                }
            }
        }

        /// <summary>
        /// Returns a string value to represent The associated <see cref="Entity" /> object
        /// that is referenced using the <see cref="EntityId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Entity")]
        [NotMapped]
        [SubType_FkSubTypeEntityId]
        [JsonIgnore]
        public string EntityValueString
        {
            get
            {
                if (Entity == null)
                {
                    if (EntityKeyString != "")
                    {
                        return "Entity " + EntityKeyString;
                    }
                    else
                    {
                        return "";
                    }
                }
                else
                {
                    return Entity.ToString();
                }
            }
        }

        #endregion

        #region Instance Methods

        /// <summary>
        /// Returns a string value to represent the SubType,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return SubTypeName;
        }

        #endregion
    }
}
