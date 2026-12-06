/****************************
 * LogicalBusinessIndexField.Auto.cs
 ****************************/
using System;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using CsfMetaWithIds.Domain.JsonConverters;
using CsfMetaWithIds.JsonConverters;
using CsfMetaWithIds.DomainRegistryClasses;

namespace CsfMetaWithIds.Domain
{
    /// <summary>
    /// A field that appears within the logical business variant of an Index in order to help consumers to find particular records
    /// </summary>
    [DataContract]
    [DebuggerDisplay("LogicalBusinessIndexField: {FieldName}")]
    [Newtonsoft.Json.JsonConverter(typeof(ScalarJsonConverter), "FieldName")]
    public partial class LogicalBusinessIndexField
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
        /// The name of the Entity
        /// NOTE: This is a reference (or partial reference) to the entity that is normally present as the parent within the DOM.
        /// A nullable data type has been chosen, with the intention that:
        /// a) the property value should be set to null and omitted from any message in which the current entity is nested within that parent entity.
        /// b) the property value should be set to a value and included in any message in which the current entity appears elsewhere in the DOM.
        /// </summary>
        [JsonIgnore]
        [DataMember]
        public string EntityName { get; set; }

        /// <summary>
        /// The name of the index
        /// NOTE: This is a reference (or partial reference) to the entity that is normally present as the parent within the DOM.
        /// A nullable data type has been chosen, with the intention that:
        /// a) the property value should be set to null and omitted from any message in which the current entity is nested within that parent entity.
        /// b) the property value should be set to a value and included in any message in which the current entity appears elsewhere in the DOM.
        /// </summary>
        [JsonIgnore]
        [DataMember]
        public string IndexName { get; set; }

        /// <summary>
        /// The DataTypeName value for the DataType
        /// NOTE: This is an implied property
        /// </summary>
        [JsonIgnore]
        public string DataTypeName
        {
            get
            {
                return Field?.Domain?.DataTypeName;
            }
        }

        /// <summary>
        /// The name of the Field
        /// </summary>
        [DataMember]
        public string FieldName { get; set; }

        #endregion

        #region Instance Methods

        /// <summary>
        /// Returns a string value to represent the LogicalBusinessIndexField,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return FieldName;
        }

        /// <summary>
        /// Links the LogicalBusinessIndexField to the parent Index and recurses in order to link up child objects similarly
        /// </summary>
        /// <param name="index"></param>
        public void Fixup(Index index)
        {
            Index = index;
            IndexRegistry = index.IndexRegistry;
        }

        #endregion

        #region Navigation Properties

        /// <summary>
        /// The registry that manages the child objects owned by the Index
        /// </summary>
        internal IndexRegistry IndexRegistry { get; private set; }

        /// <summary>
        /// The associated <see cref="Index" /> object
        /// </summary>
        [JsonIgnore]
        public Index Index { get; private set; }

        /// <summary>
        /// The set of child <see cref="LogicalBusinessRelationshipField" /> objects
        /// </summary>
        [JsonIgnore]
        public IImmutableList<LogicalBusinessRelationshipField> LogicalBusinessRelationshipFields => IndexRegistry
            .EntityRegistry
            .ModelRegistry
            .GetLogicalBusinessRelationshipFieldsByParentEntityNameParentIndexNameParentFieldName(EntityName, IndexName, FieldName);

        /// <summary>
        /// The associated <see cref="Field" /> object
        /// </summary>
        [JsonIgnore]
        public Field Field => IndexRegistry
            .EntityRegistry
            .FindFieldByFieldName(FieldName);

        #endregion
    }
}
