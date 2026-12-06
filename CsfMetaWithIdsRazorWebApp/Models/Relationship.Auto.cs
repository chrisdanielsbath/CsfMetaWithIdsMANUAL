/****************************
 * Relationship.Auto.cs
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
    /// A relationship that exists between two classes of record (i.e. between two Entities)
    /// </summary>
    public partial class Relationship
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the Relationship
        /// </summary>
        [Display(Name = "Relationship Id")]
        [JsonIgnore]
        public int? RelationshipId { get; set; }

        /// <summary>
        /// The ID of the Model
        /// </summary>
        [Required]
        [Display(Name = "Model Id")]
        [Relationship_AkRelationshipModelIdRelationshipName]
        [Relationship_FkRelationshipModelId]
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
        /// The name of the Relationship
        /// </summary>
        [Required]
        [Display(Name = "Relationship Name")]
        [MaxLength(200)]
        [Relationship_AkRelationshipModelIdRelationshipName]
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
        [Relationship_FkRelationshipChildEntityId]
        [JsonIgnore]
        public int? ChildEntityId { get; set; }

        /// <summary>
        /// The name of the child Entity
        /// </summary>
        [NotMapped]
        [Display(Name = "Child Entity Name")]
        [MaxLength(200)]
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
        [Relationship_FkRelationshipParentEntityId]
        [JsonIgnore]
        public int? ParentEntityId { get; set; }

        /// <summary>
        /// The name of the parent entity
        /// </summary>
        [NotMapped]
        [Display(Name = "Parent Entity Name")]
        [MaxLength(200)]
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
        [Relationship_FkRelationshipParentIndexId]
        [JsonIgnore]
        public int? ParentIndexId { get; set; }

        /// <summary>
        /// The name of the parent index
        /// </summary>
        [NotMapped]
        [Display(Name = "Parent Index Name")]
        [MaxLength(200)]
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
        [Relationship_FkRelationshipChildFieldFamilyId]
        [JsonIgnore]
        public int? ChildFieldFamilyId { get; set; }

        /// <summary>
        /// The name of the Field Family of which fields that reference the Child Entity are a member
        /// </summary>
        [NotMapped]
        [Display(Name = "Child Field Family Name")]
        [MaxLength(200)]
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
        [Relationship_FkRelationshipParentFieldFamilyId]
        [JsonIgnore]
        public int? ParentFieldFamilyId { get; set; }

        /// <summary>
        /// The name of the Field Family of which fields that reference the Parent Entity are a member
        /// </summary>
        [NotMapped]
        [Display(Name = "Parent Field Family Name")]
        [MaxLength(200)]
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
        public ConceptualRelationshipType? ConceptualRelationshipType { get; set; }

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
        public SelectorType? SelectorType { get; set; }

        /// <summary>
        /// The detailed manner in which the relationship is expressed within hierarchical structures such as XML documents or JSON documents
        /// </summary>
        [Display(Name = "Relationship Type")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public RelationshipType? RelationshipType { get; set; }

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

        /// <summary>
        /// Returns a string value to represent the unique identifier for the Relationship
        /// </summary>
        [NotMapped]
        [JsonIgnore]
        public string PkString
        {
            get
            {
                return 
                    RelationshipId.ToString();
            }
        }

        /// <summary>
        /// Returns a string value to represent the Relationship,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        [NotMapped]
        [JsonIgnore]
        public string ValueString
        {
            get
            {
                return RelationshipName;
            }
        }

        /// <summary>
        /// Returns a string value to represent the unique identifier for The associated <see cref="Model" /> object
        /// that is referenced using the <see cref="ModelId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Model")]
        [NotMapped]
        [Relationship_FkRelationshipModelId]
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
        /// Returns a string value to represent the unique identifier for The Child <see cref="Entity" /> object
        /// that is referenced using the <see cref="ChildEntityId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Child Entity")]
        [NotMapped]
        [Relationship_FkRelationshipChildEntityId]
        [JsonIgnore]
        public string ChildEntityKeyString
        {
            get
            {
                if ((ChildEntityId == null))
                {
                    return "";
                }
                else
                {
                    return ChildEntityId.ToString();
                }
            }
            set
            {
                if (value == null)
                {
                    ChildEntityId = null;
                }
                else
                {
                    ChildEntityId = (value == "" ? null : int.Parse(value));
                }
            }
        }

        /// <summary>
        /// Returns a string value to represent the unique identifier for The Parent <see cref="Entity" /> object
        /// that is referenced using the <see cref="ParentEntityId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Parent Entity")]
        [NotMapped]
        [Relationship_FkRelationshipParentEntityId]
        [JsonIgnore]
        public string ParentEntityKeyString
        {
            get
            {
                if ((ParentEntityId == null))
                {
                    return "";
                }
                else
                {
                    return ParentEntityId.ToString();
                }
            }
            set
            {
                if (value == null)
                {
                    ParentEntityId = null;
                }
                else
                {
                    ParentEntityId = (value == "" ? null : int.Parse(value));
                }
            }
        }

        /// <summary>
        /// Returns a string value to represent the unique identifier for The Parent <see cref="Index" /> object
        /// that is referenced using the <see cref="ParentIndexId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Parent Index")]
        [NotMapped]
        [Relationship_FkRelationshipParentIndexId]
        [JsonIgnore]
        public string ParentIndexKeyString
        {
            get
            {
                if ((ParentIndexId == null))
                {
                    return "";
                }
                else
                {
                    return ParentIndexId.ToString();
                }
            }
            set
            {
                if (value == null)
                {
                    ParentIndexId = null;
                }
                else
                {
                    ParentIndexId = (value == "" ? null : int.Parse(value));
                }
            }
        }

        /// <summary>
        /// Returns a string value to represent the unique identifier for The Child <see cref="FieldFamily" /> object
        /// that is referenced using the <see cref="ChildFieldFamilyId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Child Field Family")]
        [NotMapped]
        [Relationship_FkRelationshipChildFieldFamilyId]
        [JsonIgnore]
        public string ChildFieldFamilyKeyString
        {
            get
            {
                if ((ChildFieldFamilyId == null))
                {
                    return "";
                }
                else
                {
                    return ChildFieldFamilyId.ToString();
                }
            }
            set
            {
                if (value == null)
                {
                    ChildFieldFamilyId = null;
                }
                else
                {
                    ChildFieldFamilyId = (value == "" ? null : int.Parse(value));
                }
            }
        }

        /// <summary>
        /// Returns a string value to represent the unique identifier for The Parent <see cref="FieldFamily" /> object
        /// that is referenced using the <see cref="ParentFieldFamilyId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Parent Field Family")]
        [NotMapped]
        [Relationship_FkRelationshipParentFieldFamilyId]
        [JsonIgnore]
        public string ParentFieldFamilyKeyString
        {
            get
            {
                if ((ParentFieldFamilyId == null))
                {
                    return "";
                }
                else
                {
                    return ParentFieldFamilyId.ToString();
                }
            }
            set
            {
                if (value == null)
                {
                    ParentFieldFamilyId = null;
                }
                else
                {
                    ParentFieldFamilyId = (value == "" ? null : int.Parse(value));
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
        [Relationship_FkRelationshipModelId]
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

        /// <summary>
        /// Returns a string value to represent The Child <see cref="Entity" /> object
        /// that is referenced using the <see cref="ChildEntityId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Child Entity")]
        [NotMapped]
        [Relationship_FkRelationshipChildEntityId]
        [JsonIgnore]
        public string ChildEntityValueString
        {
            get
            {
                if (ChildEntity == null)
                {
                    if (ChildEntityKeyString != "")
                    {
                        return "Entity " + ChildEntityKeyString;
                    }
                    else
                    {
                        return "";
                    }
                }
                else
                {
                    return ChildEntity.ToString();
                }
            }
        }

        /// <summary>
        /// Returns a string value to represent The Parent <see cref="Entity" /> object
        /// that is referenced using the <see cref="ParentEntityId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Parent Entity")]
        [NotMapped]
        [Relationship_FkRelationshipParentEntityId]
        [JsonIgnore]
        public string ParentEntityValueString
        {
            get
            {
                if (ParentEntity == null)
                {
                    if (ParentEntityKeyString != "")
                    {
                        return "Entity " + ParentEntityKeyString;
                    }
                    else
                    {
                        return "";
                    }
                }
                else
                {
                    return ParentEntity.ToString();
                }
            }
        }

        /// <summary>
        /// Returns a string value to represent The Parent <see cref="Index" /> object
        /// that is referenced using the <see cref="ParentIndexId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Parent Index")]
        [NotMapped]
        [Relationship_FkRelationshipParentIndexId]
        [JsonIgnore]
        public string ParentIndexValueString
        {
            get
            {
                if (ParentIndex == null)
                {
                    if (ParentIndexKeyString != "")
                    {
                        return "Index " + ParentIndexKeyString;
                    }
                    else
                    {
                        return "";
                    }
                }
                else
                {
                    return ParentIndex.ToString();
                }
            }
        }

        /// <summary>
        /// Returns a string value to represent The Child <see cref="FieldFamily" /> object
        /// that is referenced using the <see cref="ChildFieldFamilyId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Child Field Family")]
        [NotMapped]
        [Relationship_FkRelationshipChildFieldFamilyId]
        [JsonIgnore]
        public string ChildFieldFamilyValueString
        {
            get
            {
                if (ChildFieldFamily == null)
                {
                    if (ChildFieldFamilyKeyString != "")
                    {
                        return "FieldFamily " + ChildFieldFamilyKeyString;
                    }
                    else
                    {
                        return "";
                    }
                }
                else
                {
                    return ChildFieldFamily.ToString();
                }
            }
        }

        /// <summary>
        /// Returns a string value to represent The Parent <see cref="FieldFamily" /> object
        /// that is referenced using the <see cref="ParentFieldFamilyId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Parent Field Family")]
        [NotMapped]
        [Relationship_FkRelationshipParentFieldFamilyId]
        [JsonIgnore]
        public string ParentFieldFamilyValueString
        {
            get
            {
                if (ParentFieldFamily == null)
                {
                    if (ParentFieldFamilyKeyString != "")
                    {
                        return "FieldFamily " + ParentFieldFamilyKeyString;
                    }
                    else
                    {
                        return "";
                    }
                }
                else
                {
                    return ParentFieldFamily.ToString();
                }
            }
        }

        #endregion

        #region Instance Methods

        /// <summary>
        /// Returns a string value to represent the Relationship,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return RelationshipName;
        }

        #endregion
    }
}
