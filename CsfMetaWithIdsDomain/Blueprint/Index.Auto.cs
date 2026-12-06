/****************************
 * Index.Auto.cs
 ****************************/
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace CsfMetaWithIds.Blueprint
{
    /// <summary>
    /// An index that makes it easier to find a given record or subset of records within the overall set of records that share the same class (i.e. within a given Entity)
    /// </summary>
    [DataContract]
    [DebuggerDisplay("Index: {IndexName}")]
    public partial class Index
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the Index
        /// NOTE: This is a persistence-only identifier.
        /// A nullable data type has been chosen, with the intention that the property value should be omitted
        /// when calling 'create' methods, and wherever the underlying store does not require identifiers for nested objects.
        /// </summary>
        [DataMember]
        public int? IndexId { get; set; }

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
        /// The name of the index
        /// </summary>
        [DataMember]
        public string IndexName { get; set; }

        /// <summary>
        /// The name of the database index
        /// </summary>
        [DataMember]
        public string DbIndexName { get; set; }

        /// <summary>
        /// The type of index
        /// </summary>
        [DataMember]
        public string IndexType { get; set; }

        /// <summary>
        /// The set of child <see cref="IndexField" /> objects
        /// </summary>
        [DataMember]
        public List<IndexField> IndexFields { get; set; }

        /// <summary>
        /// The set of child <see cref="LogicalIndexField" /> objects
        /// </summary>
        [DataMember]
        public List<LogicalIndexField> LogicalIndexFields { get; set; }

        /// <summary>
        /// The set of child <see cref="LogicalBusinessIndexField" /> objects
        /// </summary>
        [DataMember]
        public List<LogicalBusinessIndexField> LogicalBusinessFields { get; set; }

        /// <summary>
        /// The set of child <see cref="BusinessIndexField" /> objects
        /// </summary>
        [DataMember]
        public List<BusinessIndexField> BusinessFields { get; set; }

        #endregion
    }
}
