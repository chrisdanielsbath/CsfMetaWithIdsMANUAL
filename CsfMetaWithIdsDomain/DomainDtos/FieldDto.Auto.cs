/****************************
 * FieldDto.Auto.cs
 ****************************/
using System;
using System.Runtime.Serialization;

namespace CsfMetaWithIds.DomainDtos
{
    /// <summary>
    /// A scalar-valued property that appears within a class (i.e. within an Entity)
    /// </summary>
    [DataContract]
    public partial class FieldDto
    {

        #region Instance Properties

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
