/****************************
 * EntityIncludePath.Auto.cs
 ****************************/
using System;
using System.Diagnostics;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using CsfMetaWithIds.Domain.JsonConverters;
using CsfMetaWithIds.JsonConverters;
using CsfMetaWithIds.DomainRegistryClasses;

namespace CsfMetaWithIds.Domain
{
    /// <summary>
    /// A Linq expression, starting from the current entity, that defines an item to be hydrated when hydrating the current entity
    /// </summary>
    [DataContract]
    [DebuggerDisplay("EntityIncludePath: {IncludePath}")]
    [Newtonsoft.Json.JsonConverter(typeof(ScalarJsonConverter), "IncludePath")]
    public partial class EntityIncludePath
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
        /// The Linq expression, starting from the current entity, that defines an item to be hydrated when hydrating the current entity, starting with the string {x.} as a placeholder for the current entity
        /// </summary>
        [DataMember]
        public string IncludePath { get; set; }

        #endregion

        #region Instance Methods

        /// <summary>
        /// Returns a string value to represent the EntityIncludePath,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return IncludePath;
        }

        /// <summary>
        /// Links the EntityIncludePath to the parent Entity and recurses in order to link up child objects similarly
        /// </summary>
        /// <param name="entity"></param>
        public void Fixup(Entity entity)
        {
            Entity = entity;
            EntityRegistry = entity.EntityRegistry;
        }

        #endregion

        #region Navigation Properties

        /// <summary>
        /// The registry that manages the child objects owned by the Entity
        /// </summary>
        internal EntityRegistry EntityRegistry { get; private set; }

        /// <summary>
        /// The associated <see cref="Entity" /> object
        /// </summary>
        [JsonIgnore]
        public Entity Entity { get; private set; }

        #endregion
    }
}
