/****************************
 * Entity.Auto.cs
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
    /// A class with a set of properties that makes it suitable to represent a particular class of real-world object
    /// </summary>
    public partial class Entity
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the Entity
        /// </summary>
        [Display(Name = "Entity Id")]
        [JsonIgnore]
        public int? EntityId { get; set; }

        /// <summary>
        /// The ID of the Model
        /// </summary>
        [Required]
        [Display(Name = "Model Id")]
        [Entity_AkEntityModelIdEntityName]
        [Entity_FkEntityModelId]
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
        /// The name of the Entity
        /// </summary>
        [Required]
        [Display(Name = "Entity Name")]
        [MaxLength(200)]
        [Entity_AkEntityModelIdEntityName]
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

        /// <summary>
        /// Returns a string value to represent the unique identifier for the Entity
        /// </summary>
        [NotMapped]
        [JsonIgnore]
        public string PkString
        {
            get
            {
                return 
                    EntityId.ToString();
            }
        }

        /// <summary>
        /// Returns a string value to represent the Entity,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        [NotMapped]
        [JsonIgnore]
        public string ValueString
        {
            get
            {
                return EntityName;
            }
        }

        /// <summary>
        /// Returns a string value to represent the unique identifier for The associated <see cref="Model" /> object
        /// that is referenced using the <see cref="ModelId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Model")]
        [NotMapped]
        [Entity_FkEntityModelId]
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
        /// Returns a string value to represent The associated <see cref="Model" /> object
        /// that is referenced using the <see cref="ModelId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Model")]
        [NotMapped]
        [Entity_FkEntityModelId]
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

        #endregion

        #region Instance Methods

        /// <summary>
        /// Returns a string value to represent the Entity,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return EntityName;
        }

        #endregion
    }
}
