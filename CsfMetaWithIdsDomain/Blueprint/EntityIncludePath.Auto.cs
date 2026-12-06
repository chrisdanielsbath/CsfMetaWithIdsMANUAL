/****************************
 * EntityIncludePath.Auto.cs
 ****************************/
using System;
using System.Diagnostics;
using System.Runtime.Serialization;
using CsfMetaWithIds.Blueprint.JsonConverters;
using CsfMetaWithIds.JsonConverters;

namespace CsfMetaWithIds.Blueprint
{
    /// <summary>
    /// A Linq expression, starting from the current entity, that defines an item to be hydrated when hydrating the current entity
    /// </summary>
    [DataContract]
    [DebuggerDisplay("EntityIncludePath: {IncludePath}")]
    [System.Text.Json.Serialization.JsonConverter(typeof(EntityIncludePathJsonConverter))]
    [Newtonsoft.Json.JsonConverter(typeof(ScalarJsonConverter), "IncludePath")]
    public partial class EntityIncludePath
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the Include Path
        /// NOTE: This is a persistence-only identifier.
        /// A nullable data type has been chosen, with the intention that the property value should be omitted
        /// when calling 'create' methods, and wherever the underlying store does not require identifiers for nested objects.
        /// </summary>
        [DataMember]
        public int? EntityIncludePathId { get; set; }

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
        /// The Linq expression, starting from the current entity, that defines an item to be hydrated when hydrating the current entity, starting with the string {x.} as a placeholder for the current entity
        /// </summary>
        [DataMember]
        public string IncludePath { get; set; }

        /// <summary>
        /// The sequence number that determines the sort order of the current item within lists or collections
        /// </summary>
        [DataMember]
        public int SeqNo { get; set; }

        #endregion
    }
}
