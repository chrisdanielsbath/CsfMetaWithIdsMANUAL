/****************************
 * Entity.Auto.cs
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
    /// A class with a set of properties that makes it suitable to represent a particular class of real-world object
    /// </summary>
    [DebuggerDisplay("Entity: {EntityName}")]
    public partial class Entity
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the Entity
        /// </summary>
        [Display(Name = "Entity Id")]
        public int EntityId { get; set; }

        /// <summary>
        /// The ID of the Model
        /// </summary>
        [Required]
        [Display(Name = "Model Id")]
        [JsonIgnore]
        public int ModelId { get; set; }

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
        /// The name of the Entity
        /// </summary>
        [Required]
        [Display(Name = "Entity Name")]
        [MaxLength(200)]
        public string EntityName { get; set; }

        /// <summary>
        /// The name of the database schema
        /// </summary>
        [Display(Name = "Db Schema Name")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DbSchemaName { get; set; }

        /// <summary>
        /// The name of the database table
        /// </summary>
        [Display(Name = "Db Table Name")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DbTableName { get; set; }

        /// <summary>
        /// The definition that describes one instance of the entity, typically starting with one of the words 'A', 'An' or 'Reflects'
        /// </summary>
        [Display(Name = "Entity Description")]
        [MaxLength(400)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string EntityDescription { get; set; }

        /// <summary>
        /// Reflects whether the entity represents a object within a collection of objects
        /// </summary>
        [Display(Name = "Is Collection Item")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsCollectionItem { get; set; }

        /// <summary>
        /// The .NET expression that should be used to derive a string represenatation of the entity, optionally involving the string {x.} as a placeholder for the entity itself
        /// </summary>
        [Display(Name = "To String Expression")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ToStringExpression { get; set; }

        /// <summary>
        /// Reflects whether instances of the entity can be created by end users
        /// </summary>
        [Display(Name = "Is Creatable")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsCreatable { get; set; }

        /// <summary>
        /// Reflects whether instances of the item can be updated by end users
        /// </summary>
        [Display(Name = "Is Updatable")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsUpdatable { get; set; }

        /// <summary>
        /// Reflects whether instances of the entity can be deleted by end users
        /// </summary>
        [Display(Name = "Is Deletable")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsDeletable { get; set; }

        /// <summary>
        /// The associated <see cref="Model" /> object
        /// that is referenced using the <see cref="ModelId" /> property
        /// </summary>
        [JsonIgnore]
        public Model Model { get; set; }

        /// <summary>
        /// The set of child <see cref="EntityIncludePath" /> objects
        /// </summary>
        public virtual ICollection<EntityIncludePath> Includes { get; set; }

        /// <summary>
        /// The set of child <see cref="FieldFamily" /> objects
        /// </summary>
        public virtual ICollection<FieldFamily> FieldFamilies { get; set; }

        /// <summary>
        /// The set of child <see cref="SubType" /> objects
        /// </summary>
        public virtual ICollection<SubType> SubTypes { get; set; }

        /// <summary>
        /// The set of child <see cref="Field" /> objects
        /// </summary>
        public virtual ICollection<Field> Fields { get; set; }

        /// <summary>
        /// The set of child <see cref="Index" /> objects
        /// </summary>
        public virtual ICollection<Index> Indexes { get; set; }

        /// <summary>
        /// The set of Parent <see cref="Relationship" /> objects
        /// </summary>
        [JsonIgnore]
        public virtual ICollection<Relationship> ParentRelationships { get; set; }

        /// <summary>
        /// The set of Child <see cref="Relationship" /> objects
        /// </summary>
        [JsonIgnore]
        public virtual ICollection<Relationship> ChildRelationships { get; set; }

        #endregion
    }
}
