/****************************
 * Field.Auto.cs
 ****************************/
using System;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using CsfMetaWithIds.DomainRegistryClasses;

namespace CsfMetaWithIds.Domain
{
    /// <summary>
    /// A scalar-valued property that appears within a class (i.e. within an Entity)
    /// </summary>
    [DataContract]
    [DebuggerDisplay("Field: {FieldName}")]
    public partial class Field
    {

        #region Instance Properties

        /// <summary>
        /// The name of the model
        /// NOTE: This is a reference (or partial reference) to the entity that is normally present as the parent within the DOM.
        /// A nullable data type has been chosen, with the intention that:
        /// a) the property value should be set to null and omitted from any message in which the current entity is nested within that parent entity.
        /// b) the property value should be set to a value and included in any message in which the current entity appears elsewhere in the DOM.
        /// </summary>
        [JsonIgnore]
        [DataMember]
        public string ModelName { get; set; }

        /// <summary>
        /// The name of the Entity
        /// NOTE: This is a reference (or partial reference) to the entity that is normally present as the parent within the DOM.
        /// A nullable data type has been chosen, with the intention that:
        /// a) the property value should be set to null and omitted from any message in which the current entity is nested within that parent entity.
        /// b) the property value should be set to a value and included in any message in which the current entity appears elsewhere in the DOM.
        /// </summary>
        [JsonIgnore]
        [DataMember]
        public string EntityName { get; set; }

        /// <summary>
        /// The name of the Field
        /// </summary>
        [DataMember]
        public string FieldName { get; set; }

        /// <summary>
        /// The name of the database column
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string DbColumnName { get; set; }

        /// <summary>
        /// The name of the Data Type
        /// NOTE: This is an implied property
        /// </summary>
        [JsonIgnore]
        public string DataTypeName
        {
            get
            {
                return Domain?.DataTypeName;
            }
        }

        /// <summary>
        /// The name of the Domain
        /// </summary>
        [DataMember]
        public string DomainName { get; set; }

        /// <summary>
        /// Reflects whether the field accepts null values
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public bool? IsNullable { get; set; }

        /// <summary>
        /// Reflects whether the field contains an auto-generated integer identity value
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public bool? IsIdentity { get; set; }

        /// <summary>
        /// Reflects whether instances of the item can be updated by end users
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public bool? IsUpdatable { get; set; }

        /// <summary>
        /// The description of the Field, typically beginning with the word 'The'
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string FieldDescription { get; set; }

        /// <summary>
        /// The label to be displayed next to this field when it appears within user interfaces
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string FieldLabel { get; set; }

        /// <summary>
        /// The string representation of an appropriate example value
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string ExampleValueAsString { get; set; }

        /// <summary>
        /// Reflects the way in which the field should be implemented within each model
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string FieldUsage { get; set; }

        /// <summary>
        /// Reflects whether the field holds the scalar value within an entity that exists to represent a scalar value
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public bool? IsScalarFieldToSerialiseInPersistenceModel { get; set; }

        /// <summary>
        /// Reflects whether the field holds the scalar value that can be used to represent a domain object
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public bool? IsScalarFieldToSerialiseInDomainModel { get; set; }

        /// <summary>
        /// Reflects whether the field holds the sequence number that determines element ordering
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public bool? IsSeqNoField { get; set; }

        /// <summary>
        /// Reflects whether the field acts as the discriminator, differentiating between different subtypes
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public bool? IsDiscriminatorField { get; set; }

        /// <summary>
        /// The name of the Field Family
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string FieldFamilyName { get; set; }

        /// <summary>
        /// The sequence number that is used to determine the order in which properties should be listed
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public int? PropertySeq { get; set; }

        /// <summary>
        /// Reflects whether the field should be rendered as an XML Attribute within XML renderings of the entity
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public bool? IsXmlAttribute { get; set; }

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

        /// <summary>
        /// Links the Field to the parent Entity and recurses in order to link up child objects similarly
        /// </summary>
        /// <param name="entity"></param>
        public void Fixup(Entity entity)
        {
            Entity = entity;
            EntityRegistry = entity.EntityRegistry;
        }

        #endregion

        #region Navigation Properties

        /// <summary>
        /// The registry that manages the child objects owned by the Entity
        /// </summary>
        internal EntityRegistry EntityRegistry { get; private set; }

        /// <summary>
        /// The associated <see cref="Entity" /> object
        /// </summary>
        [JsonIgnore]
        public Entity Entity { get; private set; }

        /// <summary>
        /// The set of child <see cref="IndexField" /> objects
        /// </summary>
        [JsonIgnore]
        public IImmutableList<IndexField> IndexFields => EntityRegistry
            .GetIndexFieldsByFieldName(FieldName);

        /// <summary>
        /// The set of child <see cref="LogicalIndexField" /> objects
        /// </summary>
        [JsonIgnore]
        public IImmutableList<LogicalIndexField> LogicalIndexFields => EntityRegistry
            .GetLogicalIndexFieldsByFieldName(FieldName);

        /// <summary>
        /// The set of child <see cref="LogicalBusinessIndexField" /> objects
        /// </summary>
        [JsonIgnore]
        public IImmutableList<LogicalBusinessIndexField> LogicalBusinessIndexFields => EntityRegistry
            .GetLogicalBusinessIndexFieldsByFieldName(FieldName);

        /// <summary>
        /// The set of child <see cref="BusinessIndexField" /> objects
        /// </summary>
        [JsonIgnore]
        public IImmutableList<BusinessIndexField> BusinessIndexFields => EntityRegistry
            .GetBusinessIndexFieldsByFieldName(FieldName);

        /// <summary>
        /// The set of child <see cref="RelationshipField" /> objects
        /// </summary>
        [JsonIgnore]
        public IImmutableList<RelationshipField> RelationshipFields => EntityRegistry
            .ModelRegistry
            .GetRelationshipFieldsByChildEntityNameChildFieldName(EntityName, FieldName);

        /// <summary>
        /// The set of child <see cref="LogicalRelationshipField" /> objects
        /// </summary>
        [JsonIgnore]
        public IImmutableList<LogicalRelationshipField> LogicalRelationshipFields => EntityRegistry
            .ModelRegistry
            .GetLogicalRelationshipFieldsByChildEntityNameChildFieldName(EntityName, FieldName);

        /// <summary>
        /// The set of child <see cref="LogicalBusinessRelationshipField" /> objects
        /// </summary>
        [JsonIgnore]
        public IImmutableList<LogicalBusinessRelationshipField> LogicalBusinessRelationshipFields => EntityRegistry
            .ModelRegistry
            .GetLogicalBusinessRelationshipFieldsByChildEntityNameChildFieldName(EntityName, FieldName);

        /// <summary>
        /// The set of child <see cref="BusinessRelationshipField" /> objects
        /// </summary>
        [JsonIgnore]
        public IImmutableList<BusinessRelationshipField> BusinessRelationshipFields => EntityRegistry
            .ModelRegistry
            .GetBusinessRelationshipFieldsByChildEntityNameChildFieldName(EntityName, FieldName);

        /// <summary>
        /// The associated <see cref="Domain" /> object
        /// </summary>
        [JsonIgnore]
        public Domain Domain => EntityRegistry
            .ModelRegistry
            .FindDomainByDomainName(DomainName);

        /// <summary>
        /// The associated <see cref="FieldFamily" /> object
        /// </summary>
        [JsonIgnore]
        public FieldFamily FieldFamily => EntityRegistry
            .FindFieldFamilyByFieldFamilyName(FieldFamilyName);

        #endregion
    }
}
