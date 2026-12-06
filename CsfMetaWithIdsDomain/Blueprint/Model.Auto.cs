/****************************
 * Model.Auto.cs
 ****************************/
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace CsfMetaWithIds.Blueprint
{
    /// <summary>
    /// An abstract description of the concepts that are relevant to a subject area, comprising Entities, Fields, Relationships and other components
    /// </summary>
    [DataContract]
    [DebuggerDisplay("Model: {ModelName}")]
    public partial class Model
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the Model
        /// NOTE: This is a persistence-only identifier.
        /// A nullable data type has been chosen, with the intention that the property value should be omitted
        /// when calling 'create' methods, and wherever the underlying store does not require identifiers for nested objects.
        /// </summary>
        [DataMember]
        public int? ModelId { get; set; }

        /// <summary>
        /// The name of the model
        /// </summary>
        [DataMember]
        public string ModelName { get; set; }

        /// <summary>
        /// The purpose for which the model has been created.  This can be either a) to act as a Blueprint, b) to describe structures used for Persistence, c) to describe a Domain, or d) to describe a Presentation layer
        /// </summary>
        [DataMember]
        public string ModelPurpose { get; set; }

        /// <summary>
        /// The default length of a string
        /// </summary>
        [DataMember]
        public int? DefaultStringLength { get; set; }

        /// <summary>
        /// The set of child <see cref="DataType" /> objects
        /// </summary>
        [DataMember]
        public List<DataType> DataTypes { get; set; }

        /// <summary>
        /// The set of child <see cref="Enumeration" /> objects
        /// </summary>
        [DataMember]
        public List<Enumeration> Enumerations { get; set; }

        /// <summary>
        /// The set of child <see cref="Domain" /> objects
        /// </summary>
        [DataMember]
        public List<Domain> Domains { get; set; }

        /// <summary>
        /// The set of child <see cref="Entity" /> objects
        /// </summary>
        [DataMember]
        public List<Entity> Entities { get; set; }

        /// <summary>
        /// The set of child <see cref="Relationship" /> objects
        /// </summary>
        [DataMember]
        public List<Relationship> Relationships { get; set; }

        #endregion
    }
}
