/****************************
 * Index.Auto.cs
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
    /// An index that makes it easier to find a given record or subset of records within the overall set of records that share the same class (i.e. within a given Entity)
    /// </summary>
    [DebuggerDisplay("Index: {IndexName}")]
    public partial class Index
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the Index
        /// </summary>
        [Display(Name = "Index Id")]
        public int IndexId { get; set; }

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
        /// The name of the index
        /// </summary>
        [Required]
        [Display(Name = "Index Name")]
        [MaxLength(200)]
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
        public string IndexType { get; set; }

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

        #endregion
    }
}
