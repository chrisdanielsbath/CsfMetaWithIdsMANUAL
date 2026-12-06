/****************************
 * Enumeration.Auto.cs
 ****************************/
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using CsfMetaWithIds.DomainRegistryClasses;

namespace CsfMetaWithIds.Domain
{
    /// <summary>
    /// A constrained vocabulary in which each value conveys a particular meaning
    /// </summary>
    [DataContract]
    [DebuggerDisplay("Enumeration: {EnumerationName}")]
    public partial class Enumeration
    {

        #region Constructors
        public Enumeration()
        {
            EnumerationRegistry = new EnumerationRegistry(this);
        }

        #endregion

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
        /// The name of the Enumeration, identifying a set of enumerated values
        /// </summary>
        [DataMember]
        public string EnumerationName { get; set; }

        /// <summary>
        /// The description of the Enumeration
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string EnumerationDescription { get; set; }

        /// <summary>
        /// The name of the Data Type
        /// </summary>
        [DataMember]
        public string DataTypeName { get; set; }

        /// <summary>
        /// The set of child <see cref="EnumerationMember" /> objects
        /// </summary>
        [DataMember]
        public IList<EnumerationMember> EnumeratedValues => EnumerationRegistry.EnumeratedValues;

        #endregion

        #region Instance Methods

        /// <summary>
        /// Returns a string value to represent the Enumeration,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return EnumerationName;
        }

        /// <summary>
        /// Links the Enumeration to the parent Model and recurses in order to link up child objects similarly
        /// </summary>
        /// <param name="model"></param>
        public void Fixup(Model model)
        {
            Model = model;
            EnumerationRegistry.ModelRegistry = model.ModelRegistry;
            foreach (EnumerationMember e in EnumeratedValues)
            {
                e.Fixup(this);
            }
        }

        #endregion

        #region Navigation Properties

        /// <summary>
        /// The registry that manages the child objects owned by the Enumeration
        /// </summary>
        internal EnumerationRegistry EnumerationRegistry { get; }

        /// <summary>
        /// The associated <see cref="Model" /> object
        /// </summary>
        [JsonIgnore]
        public Model Model { get; private set; }

        /// <summary>
        /// The set of Derived <see cref="Domain" /> objects
        /// </summary>
        [JsonIgnore]
        public IImmutableList<Domain> DerivedDomains => EnumerationRegistry
            .ModelRegistry
            .GetDerivedDomainsByEnumerationName(EnumerationName);

        /// <summary>
        /// The associated <see cref="DataType" /> object
        /// </summary>
        [JsonIgnore]
        public DataType DataType => EnumerationRegistry
            .ModelRegistry
            .FindDataTypeByDataTypeName(DataTypeName);

        #endregion
    }
}
