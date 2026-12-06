/****************************
 * LogicalBusinessIndexField.Auto.cs
 ****************************/
using System;
using System.Diagnostics;
using System.Runtime.Serialization;
using CsfMetaWithIds.Blueprint.JsonConverters;
using CsfMetaWithIds.JsonConverters;

namespace CsfMetaWithIds.Blueprint
{
    /// <summary>
    /// A field that appears within the logical business variant of an Index in order to help consumers to find particular records
    /// </summary>
    [DataContract]
    [DebuggerDisplay("LogicalBusinessIndexField: {FieldName}")]
    [System.Text.Json.Serialization.JsonConverter(typeof(LogicalBusinessIndexFieldJsonConverter))]
    [Newtonsoft.Json.JsonConverter(typeof(ScalarJsonConverter), "FieldName")]
    public partial class LogicalBusinessIndexField
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the LogicalBusinessIndexField
        /// NOTE: This is a persistence-only identifier.
        /// A nullable data type has been chosen, with the intention that the property value should be omitted
        /// when calling 'create' methods, and wherever the underlying store does not require identifiers for nested objects.
        /// </summary>
        [DataMember]
        public int? LogicalBusinessIndexFieldId { get; set; }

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
        /// </summary>
        [DataMember]
        public int EntityId { get; set; }

        /// <summary>
        /// The name of the Entity
        /// </summary>
        [DataMember]
        public string EntityName { get; set; }

        /// <summary>
        /// The ID of the Index
        /// NOTE: This is a reference (or partial reference) to the entity that is normally present as the parent within the DOM.
        /// A nullable data type has been chosen, with the intention that:
        /// a) the property value should be set to null and omitted from any message in which the current entity is nested within that parent entity.
        /// b) the property value should be set to a value and included in any message in which the current entity appears elsewhere in the DOM.
        /// </summary>
        [DataMember]
        public int? IndexId { get; set; }

        /// <summary>
        /// The name of the index
        /// </summary>
        [DataMember]
        public string IndexName { get; set; }

        /// <summary>
        /// The ID of the DataType
        /// </summary>
        [DataMember]
        public int? DataTypeId { get; set; }

        /// <summary>
        /// The DataTypeName value for the DataType
        /// </summary>
        [DataMember]
        public string DataTypeName { get; set; }

        /// <summary>
        /// The ID of the Field
        /// </summary>
        [DataMember]
        public int FieldId { get; set; }

        /// <summary>
        /// The name of the Field
        /// </summary>
        [DataMember]
        public string FieldName { get; set; }

        /// <summary>
        /// The sequence number that determines the sort order of the current item within lists or collections
        /// </summary>
        [DataMember]
        public int SeqNo { get; set; }

        #endregion
    }
}
