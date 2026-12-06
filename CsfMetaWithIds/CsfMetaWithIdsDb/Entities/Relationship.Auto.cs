/****************************
 * Relationship.Auto.cs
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
    /// A relationship that exists between two classes of record (i.e. between two Entities)
    /// </summary>
    [DebuggerDisplay("Relationship: {RelationshipName}")]
    public partial class Relationship
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the Relationship
        /// </summary>
        [Display(Name = "Relationship Id")]
        public int RelationshipId { get; set; }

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
        /// The name of the Relationship
        /// </summary>
        [Required]
        [Display(Name = "Relationship Name")]
        [MaxLength(200)]
        public string RelationshipName { get; set; }

        /// <summary>
        /// The name of the database foreign key constraint that represents the relationship
        /// </summary>
        [Display(Name = "Db Foreign Key Name")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DbForeignKeyName { get; set; }

        /// <summary>
        /// The name that is used to describe the collection of child entities
        /// </summary>
        [Display(Name = "Child Collection Name")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ChildCollectionName { get; set; }

        /// <summary>
        /// The name of a single item within the collection of child entities
        /// </summary>
        [Display(Name = "Child Item Name")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ChildItemName { get; set; }

        /// <summary>
        /// The sequence number of the property (of the parent entity) which returns the child entity or the collection of child entities
        /// </summary>
        [Display(Name = "Child Property Seq")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? ChildPropertySeq { get; set; }

        /// <summary>
        /// The description of the property (of the parent entity) which is used to access the child entity or the collection of child entities
        /// </summary>
        [Display(Name = "Child Property Description")]
        [MaxLength(400)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ChildPropertyDescription { get; set; }

        /// <summary>
        /// The verb phrase that should appear in statements of the form 'A [parent entity] [VERB PHRASE] [a child entity | a number of child entities]'
        /// </summary>
        [Display(Name = "Child Verb Phrase")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ChildVerbPhrase { get; set; }

        /// <summary>
        /// The qualifier that should appear in statements of the form 'A [parent entity] [verb phrase] [a | a number of] [QUALIFIER] [child entity | child entities]'
        /// </summary>
        [Display(Name = "Child Qualifier")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ChildQualifier { get; set; }

        /// <summary>
        /// The ID of the child Entity
        /// </summary>
        [Required]
        [Display(Name = "Child Entity Id")]
        public int ChildEntityId { get; set; }

        /// <summary>
        /// The name of the child Entity
        /// </summary>
        [NotMapped]
        [Display(Name = "Child Entity Name")]
        [MaxLength(200)]
        [JsonIgnore]
        public string ChildEntityName
        {
            get
            {
                return ChildEntity?.EntityName;
            }
        }

        /// <summary>
        /// The name of the property (of the child entity) which returns the parent entity
        /// </summary>
        [Display(Name = "Parent Property Name")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ParentPropertyName { get; set; }

        /// <summary>
        /// The description of the property (of the child entity) which returns the parent entity
        /// </summary>
        [Display(Name = "Parent Property Description")]
        [MaxLength(400)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ParentPropertyDescription { get; set; }

        /// <summary>
        /// The sequence number of the property (of the child entity) which returns the parent entity
        /// </summary>
        [Display(Name = "Parent Property Seq")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? ParentPropertySeq { get; set; }

        /// <summary>
        /// The verb phrase that should appear in statements of the form 'A [child entity] [VERB PHRASE] a [parent entity]'
        /// </summary>
        [Display(Name = "Parent Verb Phrase")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ParentVerbPhrase { get; set; }

        /// <summary>
        /// The qualifier that should appear in statements of the form 'A [child entity] [verb phrase] a [parent entity] (as a [QUALIFIER] [parent entity])'
        /// </summary>
        [Display(Name = "Parent Qualifier")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ParentQualifier { get; set; }

        /// <summary>
        /// The ID of the parent entity
        /// </summary>
        [Required]
        [Display(Name = "Parent Entity Id")]
        public int ParentEntityId { get; set; }

        /// <summary>
        /// The name of the parent entity
        /// </summary>
        [NotMapped]
        [Display(Name = "Parent Entity Name")]
        [MaxLength(200)]
        [JsonIgnore]
        public string ParentEntityName
        {
            get
            {
                return ParentEntity?.EntityName;
            }
        }

        /// <summary>
        /// The ID of the parent index
        /// </summary>
        [Required]
        [Display(Name = "Parent Index Id")]
        public int ParentIndexId { get; set; }

        /// <summary>
        /// The name of the parent index
        /// </summary>
        [NotMapped]
        [Display(Name = "Parent Index Name")]
        [MaxLength(200)]
        [JsonIgnore]
        public string ParentIndexName
        {
            get
            {
                return ParentIndex?.IndexName;
            }
        }

        /// <summary>
        /// The ID of the Field Family of which fields that reference the Child Entity are a member
        /// </summary>
        [Required]
        [Display(Name = "Child Field Family Id")]
        public int ChildFieldFamilyId { get; set; }

        /// <summary>
        /// The name of the Field Family of which fields that reference the Child Entity are a member
        /// </summary>
        [NotMapped]
        [Display(Name = "Child Field Family Name")]
        [MaxLength(200)]
        [JsonIgnore]
        public string ChildFieldFamilyName
        {
            get
            {
                return ChildFieldFamily?.FieldFamilyName;
            }
        }

        /// <summary>
        /// The ID of the Field Family of which fields that reference the Parent Entity are a member
        /// </summary>
        [Required]
        [Display(Name = "Parent Field Family Id")]
        public int ParentFieldFamilyId { get; set; }

        /// <summary>
        /// The name of the Field Family of which fields that reference the Parent Entity are a member
        /// </summary>
        [NotMapped]
        [Display(Name = "Parent Field Family Name")]
        [MaxLength(200)]
        [JsonIgnore]
        public string ParentFieldFamilyName
        {
            get
            {
                return ParentFieldFamily?.FieldFamilyName;
            }
        }

        /// <summary>
        /// The qualifier that should appear in statements of the form 'A [parent entity] [verb phrase] a [grandparent entity] (as a [QUALIFIER] [grandparent entity])'
        /// </summary>
        [Display(Name = "Grandparent Qualifier")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string GrandparentQualifier { get; set; }

        /// <summary>
        /// The type of relationship to be used within conceptual models
        /// </summary>
        [Display(Name = "Conceptual Relationship Type")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ConceptualRelationshipType { get; set; }

        /// <summary>
        /// Reflects whether the identifying properties of the parent object should be propagated down the object hierarchy
        /// </summary>
        [Display(Name = "Is Propagating")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsPropagating { get; set; }

        /// <summary>
        /// The minimum permissible number of occurrences of the child Entity
        /// </summary>
        [Display(Name = "Min Occurrences")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? MinOccurrences { get; set; }

        /// <summary>
        /// The maximum permissible number of occurrences of the child Entity
        /// </summary>
        [Display(Name = "Max Occurrences")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? MaxOccurrences { get; set; }

        /// <summary>
        /// The type of control that should be used when collecting data for this field
        /// </summary>
        [Display(Name = "Selector Type")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SelectorType { get; set; }

        /// <summary>
        /// The detailed manner in which the relationship is expressed within hierarchical structures such as XML documents or JSON documents
        /// </summary>
        [Display(Name = "Relationship Type")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RelationshipType { get; set; }

        /// <summary>
        /// Reflects whether an explicit complex xml element should be used to represent the collection as a whole, within XML renditions
        /// </summary>
        [Display(Name = "Output Explicit Xml Collection Element")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? OutputExplicitXmlCollectionElement { get; set; }

        /// <summary>
        /// The associated <see cref="Model" /> object
        /// that is referenced using the <see cref="ModelId" /> property
        /// </summary>
        [JsonIgnore]
        public Model Model { get; set; }

        /// <summary>
        /// The Child <see cref="Entity" /> object
        /// that is referenced using the <see cref="ChildEntityId" /> property
        /// </summary>
        [JsonIgnore]
        public Entity ChildEntity { get; set; }

        /// <summary>
        /// The Parent <see cref="Entity" /> object
        /// that is referenced using the <see cref="ParentEntityId" /> property
        /// </summary>
        [JsonIgnore]
        public Entity ParentEntity { get; set; }

        /// <summary>
        /// The Parent <see cref="Index" /> object
        /// that is referenced using the <see cref="ParentIndexId" /> property
        /// </summary>
        [JsonIgnore]
        public Index ParentIndex { get; set; }

        /// <summary>
        /// The Child <see cref="FieldFamily" /> object
        /// that is referenced using the <see cref="ChildFieldFamilyId" /> property
        /// </summary>
        [JsonIgnore]
        public FieldFamily ChildFieldFamily { get; set; }

        /// <summary>
        /// The Parent <see cref="FieldFamily" /> object
        /// that is referenced using the <see cref="ParentFieldFamilyId" /> property
        /// </summary>
        [JsonIgnore]
        public FieldFamily ParentFieldFamily { get; set; }

        /// <summary>
        /// The set of child <see cref="RelationshipField" /> objects
        /// </summary>
        public virtual ICollection<RelationshipField> RelationshipFields { get; set; }

        /// <summary>
        /// The set of child <see cref="LogicalRelationshipField" /> objects
        /// </summary>
        public virtual ICollection<LogicalRelationshipField> LogicalRelationshipFields { get; set; }

        /// <summary>
        /// The set of child <see cref="LogicalBusinessRelationshipField" /> objects
        /// </summary>
        public virtual ICollection<LogicalBusinessRelationshipField> LogicalBusinessRelationshipFields { get; set; }

        /// <summary>
        /// The set of child <see cref="BusinessRelationshipField" /> objects
        /// </summary>
        public virtual ICollection<BusinessRelationshipField> BusinessRelationshipFields { get; set; }

        #endregion
    }
}
