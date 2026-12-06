/****************************
 * EnumerationMember.Auto.cs
 ****************************/
using System;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace CsfMetaWithIds.Blueprint
{
    /// <summary>
    /// An item within a constrained vocabulary
    /// </summary>
    [DataContract]
    [DebuggerDisplay("EnumerationMember: {EnumeratedValue}")]
    public partial class EnumerationMember
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the EnumerationMember
        /// NOTE: This is a persistence-only identifier.
        /// A nullable data type has been chosen, with the intention that the property value should be omitted
        /// when calling 'create' methods, and wherever the underlying store does not require identifiers for nested objects.
        /// </summary>
        [DataMember]
        public int? EnumerationMemberId { get; set; }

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
        /// The ID of the Data Type
        /// </summary>
        [DataMember]
        public int DataTypeId { get; set; }

        /// <summary>
        /// The name of the Data Type
        /// </summary>
        [DataMember]
        public string DataTypeName { get; set; }

        /// <summary>
        /// The ID of the Enumeration
        /// NOTE: This is a reference (or partial reference) to the entity that is normally present as the parent within the DOM.
        /// A nullable data type has been chosen, with the intention that:
        /// a) the property value should be set to null and omitted from any message in which the current entity is nested within that parent entity.
        /// b) the property value should be set to a value and included in any message in which the current entity appears elsewhere in the DOM.
        /// </summary>
        [DataMember]
        public int? EnumerationId { get; set; }

        /// <summary>
        /// The name of the Enumeration, identifying a set of enumerated values
        /// </summary>
        [DataMember]
        public string EnumerationName { get; set; }

        /// <summary>
        /// The selected value from the Enumeration, conveying a particular meaning
        /// </summary>
        [DataMember]
        public string EnumeratedValue { get; set; }

        /// <summary>
        /// The description of the Enumerated Value
        /// </summary>
        [DataMember]
        public string EnumeratedValueDescription { get; set; }

        #endregion
    }
}
