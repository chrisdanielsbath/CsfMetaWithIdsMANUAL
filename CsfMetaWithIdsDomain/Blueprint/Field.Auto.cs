/****************************
 * Field.Auto.cs
 ****************************/
using System;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace CsfMetaWithIds.Blueprint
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
        /// The ID of the Field
        /// NOTE: This is a persistence-only identifier.
        /// A nullable data type has been chosen, with the intention that the property value should be omitted
        /// when calling 'create' methods, and wherever the underlying store does not require identifiers for nested objects.
        /// </summary>
        [DataMember]
        public int? FieldId { get; set; }

        /// <summary>
        /// The ID of the Model
        /// </summary>
        [DataMember]
        public int ModelId { get; set; }

        /// <summary>
        /// The name of the model
        /// </summary>
        [DataMember]
        public string ModelName { get; set; }

        /// <summary>
        /// The ID of the Entity
        /// NOTE: This is a reference (or partial reference) to the entity that is normally present as the parent within the DOM.
        /// A nullable data type has been chosen, with the intention that:
        /// a) the property value should be set to null and omitted from any message in which the current entity is nested within that parent entity.
        /// b) the property value should be set to a value and included in any message in which the current entity appears elsewhere in the DOM.
        /// </summary>
        [DataMember]
        public int? EntityId { get; set; }

        /// <summary>
        /// The name of the Entity
        /// </summary>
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
        [DataMember]
        public string DbColumnName { get; set; }

        /// <summary>
        /// The ID of the Data Type
        /// </summary>
        [DataMember]
        public int? DataTypeId { get; set; }

        /// <summary>
        /// The name of the Data Type
        /// </summary>
        [DataMember]
        public string DataTypeName { get; set; }

        /// <summary>
        /// The ID of the Domain
        /// </summary>
        [DataMember]
        public int DomainId { get; set; }

        /// <summary>
        /// The name of the Domain
        /// </summary>
        [DataMember]
        public string DomainName { get; set; }

        /// <summary>
        /// Reflects whether the field accepts null values
        /// </summary>
        [DataMember]
        public bool? IsNullable { get; set; }

        /// <summary>
        /// Reflects whether the field contains an auto-generated integer identity value
        /// </summary>
        [DataMember]
        public bool? IsIdentity { get; set; }

        /// <summary>
        /// Reflects whether instances of the item can be updated by end users
        /// </summary>
        [DataMember]
        public bool? IsUpdatable { get; set; }

        /// <summary>
        /// The description of the Field, typically beginning with the word 'The'
        /// </summary>
        [DataMember]
        public string FieldDescription { get; set; }

        /// <summary>
        /// The label to be displayed next to this field when it appears within user interfaces
        /// </summary>
        [DataMember]
        public string FieldLabel { get; set; }

        /// <summary>
        /// The string representation of an appropriate example value
        /// </summary>
        [DataMember]
        public string ExampleValueAsString { get; set; }

        /// <summary>
        /// Reflects the way in which the field should be implemented within each model
        /// </summary>
        [DataMember]
        public string FieldUsage { get; set; }

        /// <summary>
        /// Reflects whether the field holds the scalar value within an entity that exists to represent a scalar value
        /// </summary>
        [DataMember]
        public bool? IsScalarFieldToSerialiseInPersistenceModel { get; set; }

        /// <summary>
        /// Reflects whether the field holds the scalar value that can be used to represent a domain object
        /// </summary>
        [DataMember]
        public bool? IsScalarFieldToSerialiseInDomainModel { get; set; }

        /// <summary>
        /// Reflects whether the field holds the sequence number that determines element ordering
        /// </summary>
        [DataMember]
        public bool? IsSeqNoField { get; set; }

        /// <summary>
        /// Reflects whether the field acts as the discriminator, differentiating between different subtypes
        /// </summary>
        [DataMember]
        public bool? IsDiscriminatorField { get; set; }

        /// <summary>
        /// The ID the Field Family
        /// </summary>
        [DataMember]
        public int? FieldFamilyId { get; set; }

        /// <summary>
        /// The name of the Field Family
        /// </summary>
        [DataMember]
        public string FieldFamilyName { get; set; }

        /// <summary>
        /// The sequence number that is used to determine the order in which properties should be listed
        /// </summary>
        [DataMember]
        public int? PropertySeq { get; set; }

        /// <summary>
        /// Reflects whether the field should be rendered as an XML Attribute within XML renderings of the entity
        /// </summary>
        [DataMember]
        public bool? IsXmlAttribute { get; set; }

        #endregion
    }
}
