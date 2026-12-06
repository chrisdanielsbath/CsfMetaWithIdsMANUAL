/****************************
 * LogicalBusinessRelationshipField.Auto.cs
 ****************************/
using System;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace CsfMetaWithIds.Blueprint
{
    /// <summary>
    /// A field that appears within the logical business variant of a Relationship in order to support navigation between Entities
    /// </summary>
    [DataContract]
    [DebuggerDisplay("LogicalBusinessRelationshipField: {ChildFieldName}")]
    public partial class LogicalBusinessRelationshipField
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the LogicalBusinessRelationshipField
        /// NOTE: This is a persistence-only identifier.
        /// A nullable data type has been chosen, with the intention that the property value should be omitted
        /// when calling 'create' methods, and wherever the underlying store does not require identifiers for nested objects.
        /// </summary>
        [DataMember]
        public int? LogicalBusinessRelationshipFieldId { get; set; }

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
        /// The ID of the child Entity
        /// </summary>
        [DataMember]
        public int ChildEntityId { get; set; }

        /// <summary>
        /// The name of the child Entity
        /// </summary>
        [DataMember]
        public string ChildEntityName { get; set; }

        /// <summary>
        /// The ID of the parent entity
        /// </summary>
        [DataMember]
        public int ParentEntityId { get; set; }

        /// <summary>
        /// The name of the parent entity
        /// </summary>
        [DataMember]
        public string ParentEntityName { get; set; }

        /// <summary>
        /// The ID of the parent index
        /// </summary>
        [DataMember]
        public int ParentIndexId { get; set; }

        /// <summary>
        /// The name of the parent index
        /// </summary>
        [DataMember]
        public string ParentIndexName { get; set; }

        /// <summary>
        /// The ID of the Relationship
        /// NOTE: This is a reference (or partial reference) to the entity that is normally present as the parent within the DOM.
        /// A nullable data type has been chosen, with the intention that:
        /// a) the property value should be set to null and omitted from any message in which the current entity is nested within that parent entity.
        /// b) the property value should be set to a value and included in any message in which the current entity appears elsewhere in the DOM.
        /// </summary>
        [DataMember]
        public int? RelationshipId { get; set; }

        /// <summary>
        /// The name of the Relationship
        /// </summary>
        [DataMember]
        public string RelationshipName { get; set; }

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
        /// The ID of the child Field
        /// </summary>
        [DataMember]
        public int ChildFieldId { get; set; }

        /// <summary>
        /// The name of the child Field
        /// </summary>
        [DataMember]
        public string ChildFieldName { get; set; }

        /// <summary>
        /// The ID of the parent Field
        /// </summary>
        [DataMember]
        public int ParentFieldId { get; set; }

        /// <summary>
        /// The name of the parent (Index) Field
        /// </summary>
        [DataMember]
        public string ParentFieldName { get; set; }

        /// <summary>
        /// The ID of the Parent LogicalBusinessIndexField
        /// </summary>
        [DataMember]
        public int ParentLogicalBusinessIndexFieldId { get; set; }

        #endregion
    }
}
