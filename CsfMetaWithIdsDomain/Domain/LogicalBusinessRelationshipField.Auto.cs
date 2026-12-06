/****************************
 * LogicalBusinessRelationshipField.Auto.cs
 ****************************/
using System;
using System.Diagnostics;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using CsfMetaWithIds.DomainRegistryClasses;

namespace CsfMetaWithIds.Domain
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
        /// The name of the child Entity
        /// </summary>
        [JsonIgnore]
        [DataMember]
        public string ChildEntityName { get; set; }

        /// <summary>
        /// The name of the parent entity
        /// </summary>
        [JsonIgnore]
        [DataMember]
        public string ParentEntityName { get; set; }

        /// <summary>
        /// The name of the parent index
        /// </summary>
        [JsonIgnore]
        [DataMember]
        public string ParentIndexName { get; set; }

        /// <summary>
        /// The name of the Relationship
        /// NOTE: This is a reference (or partial reference) to the entity that is normally present as the parent within the DOM.
        /// A nullable data type has been chosen, with the intention that:
        /// a) the property value should be set to null and omitted from any message in which the current entity is nested within that parent entity.
        /// b) the property value should be set to a value and included in any message in which the current entity appears elsewhere in the DOM.
        /// </summary>
        [JsonIgnore]
        [DataMember]
        public string RelationshipName { get; set; }

        /// <summary>
        /// The DataTypeName value for the DataType
        /// NOTE: This is an implied property
        /// </summary>
        [JsonIgnore]
        public string DataTypeName
        {
            get
            {
                return ChildField?.Domain?.DataTypeName;
            }
        }

        /// <summary>
        /// The name of the child Field
        /// </summary>
        [DataMember]
        public string ChildFieldName { get; set; }

        /// <summary>
        /// The name of the parent (Index) Field
        /// </summary>
        [DataMember]
        public string ParentFieldName { get; set; }

        #endregion

        #region Instance Methods

        /// <summary>
        /// Returns a string value to represent the LogicalBusinessRelationshipField,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return ChildFieldName;
        }

        /// <summary>
        /// Links the LogicalBusinessRelationshipField to the parent Relationship and recurses in order to link up child objects similarly
        /// </summary>
        /// <param name="relationship"></param>
        public void Fixup(Relationship relationship)
        {
            Relationship = relationship;
            RelationshipRegistry = relationship.RelationshipRegistry;
        }

        #endregion

        #region Navigation Properties

        /// <summary>
        /// The registry that manages the child objects owned by the Relationship
        /// </summary>
        internal RelationshipRegistry RelationshipRegistry { get; private set; }

        /// <summary>
        /// The associated <see cref="Relationship" /> object
        /// </summary>
        [JsonIgnore]
        public Relationship Relationship { get; private set; }

        /// <summary>
        /// The Child <see cref="Field" /> object
        /// </summary>
        [JsonIgnore]
        public Field ChildField => RelationshipRegistry
            .ModelRegistry
            .FindEntityByEntityName(ChildEntityName)
            .EntityRegistry
            .FindFieldByFieldName(ChildFieldName);

        /// <summary>
        /// The Parent <see cref="LogicalBusinessIndexField" /> object
        /// </summary>
        [JsonIgnore]
        public LogicalBusinessIndexField ParentLogicalBusinessIndexField => RelationshipRegistry
            .ModelRegistry
            .FindEntityByEntityName(ParentEntityName)
            .EntityRegistry
            .FindIndexByIndexName(ParentIndexName)
            .IndexRegistry
            .FindLogicalBusinessFieldByFieldName(ParentFieldName);

        #endregion
    }
}
