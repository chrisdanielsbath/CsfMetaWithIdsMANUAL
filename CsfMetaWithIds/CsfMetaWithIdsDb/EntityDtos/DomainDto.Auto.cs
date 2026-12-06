/****************************
 * DomainDto.Auto.cs
 ****************************/
using System;
using System.Runtime.Serialization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EntityDtos
{
    /// <summary>
    /// A specialised data type that determines the type of values a scalar variable may take
    /// </summary>
    [DataContract]
    public partial class DomainDto
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the Domain
        /// NOTE: This is a persistence-only identifier.
        /// A nullable data type has been chosen, with the intention that the property value should be omitted
        /// when calling 'create' methods.
        /// </summary>
        [DataMember]
        public int? DomainId { get; set; }

        /// <summary>
        /// The ID of the Model
        /// </summary>
        [DataMember]
        public int ModelId { get; set; }

        /// <summary>
        /// The name of the Domain
        /// </summary>
        [DataMember]
        public string DomainName { get; set; }

        /// <summary>
        /// The type of domain.  This can be a) a Basic domain, b) a domain corresponding to an Enumeration or, c) a domain that is based on another domain, placing Restrictions upon the allowable values
        /// </summary>
        [DataMember]
        public string DomainType { get; set; }

        /// <summary>
        /// The default description to be assigned to fields within this domain
        /// </summary>
        [DataMember]
        public string DomainDescription { get; set; }

        /// <summary>
        /// The ID of the Data Type
        /// </summary>
        [DataMember]
        public int? DataTypeId { get; set; }

        /// <summary>
        /// The ID of the Enumeration
        /// </summary>
        [DataMember]
        public int? EnumerationId { get; set; }

        /// <summary>
        /// The ID of the Domain on which the present Domain is based
        /// </summary>
        [DataMember]
        public int? BasedOnDomainId { get; set; }

        /// <summary>
        /// The string representation of an appropriate example value
        /// </summary>
        [DataMember]
        public string ExampleValueAsString { get; set; }

        /// <summary>
        /// The minimum permissible length of a string value, in characters
        /// </summary>
        [DataMember]
        public int? MinLength { get; set; }

        /// <summary>
        /// The maximum permissible length of a string value, in characters
        /// </summary>
        [DataMember]
        public int? MaxLength { get; set; }

        /// <summary>
        /// The minimum permissible numeric value
        /// </summary>
        [DataMember]
        public decimal? MinValue { get; set; }

        /// <summary>
        /// The maximum permissible numeric value
        /// </summary>
        [DataMember]
        public decimal? MaxValue { get; set; }

        /// <summary>
        /// The maximum number of digits permitted
        /// </summary>
        [DataMember]
        public int? TotalDigits { get; set; }

        /// <summary>
        /// The maximum number of decimal places permitted
        /// </summary>
        [DataMember]
        public int? DecimalPlaces { get; set; }

        /// <summary>
        /// The maximum number of decimal places permitted when representing fractions of a second
        /// </summary>
        [DataMember]
        public int? DatePrecision { get; set; }

        /// <summary>
        /// The associated <see cref="ModelLiteDto" /> object
        /// </summary>
        [DataMember]
        public ModelLiteDto Model { get; set; }

        /// <summary>
        /// The associated <see cref="DataTypeLiteDto" /> object
        /// </summary>
        [DataMember]
        public DataTypeLiteDto DataType { get; set; }

        /// <summary>
        /// The associated <see cref="EnumerationLiteDto" /> object
        /// </summary>
        [DataMember]
        public EnumerationLiteDto Enumeration { get; set; }

        /// <summary>
        /// The BasedOn <see cref="DomainLiteDto" /> object
        /// </summary>
        [DataMember]
        public DomainLiteDto BasedOnDomain { get; set; }

        #endregion
    }
}
