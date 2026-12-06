/****************************
 * Field.Auto.cs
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
    /// A scalar-valued property that appears within a class (i.e. within an Entity)
    /// </summary>
    public partial class Field
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the Field
        /// </summary>
        [Display(Name = "Field Id")]
        [JsonIgnore]
        public int? FieldId { get; set; }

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
        [Field_AkFieldEntityIdFieldName]
        [Field_FkFieldEntityId]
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
        /// The name of the Field
        /// </summary>
        [Required]
        [Display(Name = "Field Name")]
        [MaxLength(200)]
        [Field_AkFieldEntityIdFieldName]
        public string FieldName { get; set; }

        /// <summary>
        /// The name of the database column
        /// </summary>
        [Display(Name = "Db Column Name")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DbColumnName { get; set; }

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
                return Domain?.DataTypeId;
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
                return Domain?.DataType?.DataTypeName;
            }
        }

        /// <summary>
        /// The ID of the Domain
        /// </summary>
        [Required]
        [Display(Name = "Domain Id")]
        [Field_FkFieldDomainId]
        [JsonIgnore]
        public int? DomainId { get; set; }

        /// <summary>
        /// The name of the Domain
        /// </summary>
        [NotMapped]
        [Display(Name = "Domain Name")]
        [MaxLength(200)]
        public string DomainName
        {
            get
            {
                return Domain?.DomainName;
            }
        }

        /// <summary>
        /// Reflects whether the field accepts null values
        /// </summary>
        [Display(Name = "Is Nullable")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsNullable { get; set; }

        /// <summary>
        /// Reflects whether the field contains an auto-generated integer identity value
        /// </summary>
        [Display(Name = "Is Identity")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsIdentity { get; set; }

        /// <summary>
        /// Reflects whether instances of the item can be updated by end users
        /// </summary>
        [Display(Name = "Is Updatable")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsUpdatable { get; set; }

        /// <summary>
        /// The description of the Field, typically beginning with the word 'The'
        /// </summary>
        [Display(Name = "Field Description")]
        [MaxLength(400)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string FieldDescription { get; set; }

        /// <summary>
        /// The label to be displayed next to this field when it appears within user interfaces
        /// </summary>
        [Display(Name = "Field Label")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string FieldLabel { get; set; }

        /// <summary>
        /// The string representation of an appropriate example value
        /// </summary>
        [Display(Name = "Example Value As String")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ExampleValueAsString { get; set; }

        /// <summary>
        /// Reflects the way in which the field should be implemented within each model
        /// </summary>
        [Display(Name = "Field Usage")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public FieldUsage? FieldUsage { get; set; }

        /// <summary>
        /// Reflects whether the field holds the scalar value within an entity that exists to represent a scalar value
        /// </summary>
        [Display(Name = "Is Scalar Field To Serialise In Persistence Model")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsScalarFieldToSerialiseInPersistenceModel { get; set; }

        /// <summary>
        /// Reflects whether the field holds the scalar value that can be used to represent a domain object
        /// </summary>
        [Display(Name = "Is Scalar Field To Serialise In Domain Model")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsScalarFieldToSerialiseInDomainModel { get; set; }

        /// <summary>
        /// Reflects whether the field holds the sequence number that determines element ordering
        /// </summary>
        [Display(Name = "Is Seq No Field")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsSeqNoField { get; set; }

        /// <summary>
        /// Reflects whether the field acts as the discriminator, differentiating between different subtypes
        /// </summary>
        [Display(Name = "Is Discriminator Field")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsDiscriminatorField { get; set; }

        /// <summary>
        /// The ID the Field Family
        /// </summary>
        [Display(Name = "Field Family Id")]
        [Field_FkFieldFieldFamilyId]
        [JsonIgnore]
        public int? FieldFamilyId { get; set; }

        /// <summary>
        /// The name of the Field Family
        /// </summary>
        [NotMapped]
        [Display(Name = "Field Family Name")]
        [MaxLength(200)]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string FieldFamilyName
        {
            get
            {
                return FieldFamily?.FieldFamilyName;
            }
        }

        /// <summary>
        /// The sequence number that is used to determine the order in which properties should be listed
        /// </summary>
        [Display(Name = "Property Seq")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? PropertySeq { get; set; }

        /// <summary>
        /// Reflects whether the field should be rendered as an XML Attribute within XML renderings of the entity
        /// </summary>
        [Display(Name = "Is Xml Attribute")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public bool? IsXmlAttribute { get; set; }

        /// <summary>
        /// The associated <see cref="Entity" /> object
        /// that is referenced using the <see cref="EntityId" /> property
        /// </summary>
        [JsonIgnore]
        public Entity Entity { get; set; }

        /// <summary>
        /// The associated <see cref="Domain" /> object
        /// that is referenced using the <see cref="DomainId" /> property
        /// </summary>
        [JsonIgnore]
        public Domain Domain { get; set; }

        /// <summary>
        /// The associated <see cref="FieldFamily" /> object
        /// that is referenced using the <see cref="FieldFamilyId" /> property
        /// </summary>
        [JsonIgnore]
        public FieldFamily FieldFamily { get; set; }

        /// <summary>
        /// The set of child <see cref="IndexField" /> objects
        /// </summary>
        [JsonIgnore]
        public virtual ICollection<IndexField> IndexFields { get; set; }

        /// <summary>
        /// The set of child <see cref="LogicalIndexField" /> objects
        /// </summary>
        [JsonIgnore]
        public virtual ICollection<LogicalIndexField> LogicalIndexFields { get; set; }

        /// <summary>
        /// The set of child <see cref="LogicalBusinessIndexField" /> objects
        /// </summary>
        [JsonIgnore]
        public virtual ICollection<LogicalBusinessIndexField> LogicalBusinessIndexFields { get; set; }

        /// <summary>
        /// The set of child <see cref="BusinessIndexField" /> objects
        /// </summary>
        [JsonIgnore]
        public virtual ICollection<BusinessIndexField> BusinessIndexFields { get; set; }

        /// <summary>
        /// The set of child <see cref="RelationshipField" /> objects
        /// </summary>
        [JsonIgnore]
        public virtual ICollection<RelationshipField> RelationshipFields { get; set; }

        /// <summary>
        /// The set of child <see cref="LogicalRelationshipField" /> objects
        /// </summary>
        [JsonIgnore]
        public virtual ICollection<LogicalRelationshipField> LogicalRelationshipFields { get; set; }

        /// <summary>
        /// The set of child <see cref="LogicalBusinessRelationshipField" /> objects
        /// </summary>
        [JsonIgnore]
        public virtual ICollection<LogicalBusinessRelationshipField> LogicalBusinessRelationshipFields { get; set; }

        /// <summary>
        /// The set of child <see cref="BusinessRelationshipField" /> objects
        /// </summary>
        [JsonIgnore]
        public virtual ICollection<BusinessRelationshipField> BusinessRelationshipFields { get; set; }

        /// <summary>
        /// Returns a string value to represent the unique identifier for the Field
        /// </summary>
        [NotMapped]
        [JsonIgnore]
        public string PkString
        {
            get
            {
                return 
                    FieldId.ToString();
            }
        }

        /// <summary>
        /// Returns a string value to represent the Field,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        [NotMapped]
        [JsonIgnore]
        public string ValueString
        {
            get
            {
                return FieldName;
            }
        }

        /// <summary>
        /// Returns a string value to represent the unique identifier for The associated <see cref="Entity" /> object
        /// that is referenced using the <see cref="EntityId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Entity")]
        [NotMapped]
        [Field_FkFieldEntityId]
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
        /// Returns a string value to represent the unique identifier for The associated <see cref="Domain" /> object
        /// that is referenced using the <see cref="DomainId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Domain")]
        [NotMapped]
        [Field_FkFieldDomainId]
        [JsonIgnore]
        public string DomainKeyString
        {
            get
            {
                if ((DomainId == null))
                {
                    return "";
                }
                else
                {
                    return DomainId.ToString();
                }
            }
            set
            {
                if (value == null)
                {
                    DomainId = null;
                }
                else
                {
                    DomainId = (value == "" ? null : int.Parse(value));
                }
            }
        }

        /// <summary>
        /// Returns a string value to represent the unique identifier for The associated <see cref="FieldFamily" /> object
        /// that is referenced using the <see cref="FieldFamilyId" /> property
        /// </summary>
        [Display(Name = "Field Family")]
        [NotMapped]
        [Field_FkFieldFieldFamilyId]
        [JsonIgnore]
        public string FieldFamilyKeyString
        {
            get
            {
                if ((FieldFamilyId == null))
                {
                    return "";
                }
                else
                {
                    return FieldFamilyId.ToString();
                }
            }
            set
            {
                if (value == null)
                {
                    FieldFamilyId = null;
                }
                else
                {
                    FieldFamilyId = (value == "" ? null : int.Parse(value));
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
        [Field_FkFieldEntityId]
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

        /// <summary>
        /// Returns a string value to represent The associated <see cref="Domain" /> object
        /// that is referenced using the <see cref="DomainId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Domain")]
        [NotMapped]
        [Field_FkFieldDomainId]
        [JsonIgnore]
        public string DomainValueString
        {
            get
            {
                if (Domain == null)
                {
                    if (DomainKeyString != "")
                    {
                        return "Domain " + DomainKeyString;
                    }
                    else
                    {
                        return "";
                    }
                }
                else
                {
                    return Domain.ToString();
                }
            }
        }

        /// <summary>
        /// Returns a string value to represent The associated <see cref="FieldFamily" /> object
        /// that is referenced using the <see cref="FieldFamilyId" /> property
        /// </summary>
        [Display(Name = "Field Family")]
        [NotMapped]
        [Field_FkFieldFieldFamilyId]
        [JsonIgnore]
        public string FieldFamilyValueString
        {
            get
            {
                if (FieldFamily == null)
                {
                    if (FieldFamilyKeyString != "")
                    {
                        return "FieldFamily " + FieldFamilyKeyString;
                    }
                    else
                    {
                        return "";
                    }
                }
                else
                {
                    return FieldFamily.ToString();
                }
            }
        }

        #endregion

        #region Instance Methods

        /// <summary>
        /// Returns a string value to represent the Field,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return FieldName;
        }

        #endregion
    }
}
