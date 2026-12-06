/****************************
 * Domain.Auto.cs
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
    /// A specialised data type that determines the type of values a scalar variable may take
    /// </summary>
    [DataContract]
    [DebuggerDisplay("Domain: {DomainName}")]
    public partial class Domain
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
        /// The name of the Domain
        /// </summary>
        [DataMember]
        public string DomainName { get; set; }

        /// <summary>
        /// The type of domain.  This can be a) a Basic domain, b) a domain corresponding to an Enumeration or, c) a domain that is based on another domain, placing Restrictions upon the allowable values
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string DomainType { get; set; }

        /// <summary>
        /// The default description to be assigned to fields within this domain
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string DomainDescription { get; set; }

        /// <summary>
        /// The name of the Data Type
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string DataTypeName { get; set; }

        /// <summary>
        /// The name of the Enumeration, identifying a set of enumerated values
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string EnumerationName { get; set; }

        /// <summary>
        /// The name of the Domain on which the present Domain is based
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string BasedOnDomainName { get; set; }

        /// <summary>
        /// The string representation of an appropriate example value
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string ExampleValueAsString { get; set; }

        /// <summary>
        /// The minimum permissible length of a string value, in characters
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public int? MinLength { get; set; }

        /// <summary>
        /// The maximum permissible length of a string value, in characters
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public int? MaxLength { get; set; }

        /// <summary>
        /// The minimum permissible numeric value
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public decimal? MinValue { get; set; }

        /// <summary>
        /// The maximum permissible numeric value
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public decimal? MaxValue { get; set; }

        /// <summary>
        /// The maximum number of digits permitted
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public int? TotalDigits { get; set; }

        /// <summary>
        /// The maximum number of decimal places permitted
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public int? DecimalPlaces { get; set; }

        /// <summary>
        /// The maximum number of decimal places permitted when representing fractions of a second
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public int? DatePrecision { get; set; }

        #endregion

        #region Instance Methods

        /// <summary>
        /// Returns a string value to represent the Domain,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return DomainName;
        }

        /// <summary>
        /// Links the Domain to the parent Model and recurses in order to link up child objects similarly
        /// </summary>
        /// <param name="model"></param>
        public void Fixup(Model model)
        {
            Model = model;
            ModelRegistry = model.ModelRegistry;
        }

        #endregion

        #region Navigation Properties

        /// <summary>
        /// The registry that manages the child objects owned by the Model
        /// </summary>
        internal ModelRegistry ModelRegistry { get; private set; }

        /// <summary>
        /// The associated <see cref="Model" /> object
        /// </summary>
        [JsonIgnore]
        public Model Model { get; private set; }

        /// <summary>
        /// The set of Derived <see cref="Domain" /> objects
        /// </summary>
        [JsonIgnore]
        public IImmutableList<Domain> DerivedDomains => ModelRegistry
            .GetDerivedDomainsByBasedOnDomainName(DomainName);

        /// <summary>
        /// The set of Derived <see cref="Field" /> objects
        /// </summary>
        [JsonIgnore]
        public IImmutableList<Field> DerivedFields => ModelRegistry
            .GetDerivedFieldsByDomainName(DomainName);

        /// <summary>
        /// The associated <see cref="DataType" /> object
        /// </summary>
        [JsonIgnore]
        public DataType DataType => ModelRegistry
            .FindDataTypeByDataTypeName(DataTypeName);

        /// <summary>
        /// The associated <see cref="Enumeration" /> object
        /// </summary>
        [JsonIgnore]
        public Enumeration Enumeration => ModelRegistry
            .FindEnumerationByEnumerationName(EnumerationName);

        /// <summary>
        /// The BasedOn <see cref="Domain" /> object
        /// </summary>
        [JsonIgnore]
        public Domain BasedOnDomain => ModelRegistry
            .FindDomainByDomainName(BasedOnDomainName);

        #endregion
    }
}
