/****************************
 * FieldFamily.Auto.cs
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
    /// A family of fields within an entity
    /// </summary>
    public partial class FieldFamily
    {

        #region Instance Properties

        /// <summary>
        /// The ID the Field Family
        /// </summary>
        [Display(Name = "Field Family Id")]
        [JsonIgnore]
        public int? FieldFamilyId { get; set; }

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
        [FieldFamily_AkFieldFamilyEntityIdFieldFamilyName]
        [FieldFamily_FkFieldFamilyEntityId]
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
        /// The name of the Field Family
        /// </summary>
        [Required]
        [Display(Name = "Field Family Name")]
        [MaxLength(200)]
        [FieldFamily_AkFieldFamilyEntityIdFieldFamilyName]
        public string FieldFamilyName { get; set; }

        /// <summary>
        /// The sequence number that determines the sort order of the current item within lists or collections
        /// </summary>
        [Required]
        [Display(Name = "Field Family Seq No")]
        [JsonIgnore]
        public int? FieldFamilySeqNo { get; set; }

        /// <summary>
        /// The associated <see cref="Entity" /> object
        /// that is referenced using the <see cref="EntityId" /> property
        /// </summary>
        [JsonIgnore]
        public Entity Entity { get; set; }

        /// <summary>
        /// The set of child <see cref="Field" /> objects
        /// </summary>
        [JsonIgnore]
        public virtual ICollection<Field> Fields { get; set; }

        /// <summary>
        /// The set of child <see cref="SubTypeFieldFamily" /> objects
        /// </summary>
        [JsonIgnore]
        public virtual ICollection<SubTypeFieldFamily> FieldFamilyRefs { get; set; }

        /// <summary>
        /// The set of Child <see cref="Relationship" /> objects
        /// </summary>
        [JsonIgnore]
        public virtual ICollection<Relationship> ChildRelationships { get; set; }

        /// <summary>
        /// The set of Parent <see cref="Relationship" /> objects
        /// </summary>
        [JsonIgnore]
        public virtual ICollection<Relationship> ParentRelationships { get; set; }

        /// <summary>
        /// Returns a string value to represent the unique identifier for the FieldFamily
        /// </summary>
        [NotMapped]
        [JsonIgnore]
        public string PkString
        {
            get
            {
                return 
                    FieldFamilyId.ToString();
            }
        }

        /// <summary>
        /// Returns a string value to represent the FieldFamily,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        [NotMapped]
        [JsonIgnore]
        public string ValueString
        {
            get
            {
                return FieldFamilyName;
            }
        }

        /// <summary>
        /// Returns a string value to represent the unique identifier for The associated <see cref="Entity" /> object
        /// that is referenced using the <see cref="EntityId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Entity")]
        [NotMapped]
        [FieldFamily_FkFieldFamilyEntityId]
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
        [FieldFamily_FkFieldFamilyEntityId]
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
        /// Returns a string value to represent the FieldFamily,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return FieldFamilyName;
        }

        #endregion
    }
}
