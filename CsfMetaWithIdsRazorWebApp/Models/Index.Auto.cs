/****************************
 * Index.Auto.cs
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
    /// An index that makes it easier to find a given record or subset of records within the overall set of records that share the same class (i.e. within a given Entity)
    /// </summary>
    public partial class Index
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the Index
        /// </summary>
        [Display(Name = "Index Id")]
        [JsonIgnore]
        public int? IndexId { get; set; }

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
        [Index_AkIndexEntityIdIndexName]
        [Index_FkIndexEntityId]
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
        /// The name of the index
        /// </summary>
        [Required]
        [Display(Name = "Index Name")]
        [MaxLength(200)]
        [Index_AkIndexEntityIdIndexName]
        public string IndexName { get; set; }

        /// <summary>
        /// The name of the database index
        /// </summary>
        [Display(Name = "Db Index Name")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DbIndexName { get; set; }

        /// <summary>
        /// The type of index
        /// </summary>
        [Display(Name = "Index Type")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public IndexType? IndexType { get; set; }

        /// <summary>
        /// The associated <see cref="Entity" /> object
        /// that is referenced using the <see cref="EntityId" /> property
        /// </summary>
        [JsonIgnore]
        public Entity Entity { get; set; }

        /// <summary>
        /// The set of child <see cref="IndexField" /> objects
        /// </summary>
        public virtual ICollection<IndexField> IndexFields { get; set; }

        /// <summary>
        /// The set of child <see cref="LogicalIndexField" /> objects
        /// </summary>
        public virtual ICollection<LogicalIndexField> LogicalIndexFields { get; set; }

        /// <summary>
        /// The set of child <see cref="LogicalBusinessIndexField" /> objects
        /// </summary>
        public virtual ICollection<LogicalBusinessIndexField> LogicalBusinessFields { get; set; }

        /// <summary>
        /// The set of child <see cref="BusinessIndexField" /> objects
        /// </summary>
        public virtual ICollection<BusinessIndexField> BusinessFields { get; set; }

        /// <summary>
        /// The set of Child <see cref="Relationship" /> objects
        /// </summary>
        [JsonIgnore]
        public virtual ICollection<Relationship> ChildRelationships { get; set; }

        /// <summary>
        /// Returns a string value to represent the unique identifier for the Index
        /// </summary>
        [NotMapped]
        [JsonIgnore]
        public string PkString
        {
            get
            {
                return 
                    IndexId.ToString();
            }
        }

        /// <summary>
        /// Returns a string value to represent the Index,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        [NotMapped]
        [JsonIgnore]
        public string ValueString
        {
            get
            {
                return IndexName;
            }
        }

        /// <summary>
        /// Returns a string value to represent the unique identifier for The associated <see cref="Entity" /> object
        /// that is referenced using the <see cref="EntityId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Entity")]
        [NotMapped]
        [Index_FkIndexEntityId]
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
        [Index_FkIndexEntityId]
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
        /// Returns a string value to represent the Index,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return IndexName;
        }

        #endregion
    }
}
