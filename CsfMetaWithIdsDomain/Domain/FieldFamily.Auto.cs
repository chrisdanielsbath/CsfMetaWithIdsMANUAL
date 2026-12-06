/****************************
 * FieldFamily.Auto.cs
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
    /// A family of fields within an entity
    /// </summary>
    [DataContract]
    [DebuggerDisplay("FieldFamily: {FieldFamilyName}")]
    [Newtonsoft.Json.JsonConverter(typeof(ScalarJsonConverter), "FieldFamilyName")]
    public partial class FieldFamily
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
        /// The name of the Field Family
        /// </summary>
        [DataMember]
        public string FieldFamilyName { get; set; }

        #endregion

        #region Instance Methods

        /// <summary>
        /// Returns a string value to represent the FieldFamily,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return FieldFamilyName;
        }

        /// <summary>
        /// Links the FieldFamily to the parent Entity and recurses in order to link up child objects similarly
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

        /// <summary>
        /// The set of child <see cref="Field" /> objects
        /// </summary>
        [JsonIgnore]
        public IImmutableList<Field> Fields => EntityRegistry
            .GetFieldsByFieldFamilyName(FieldFamilyName);

        /// <summary>
        /// The set of child <see cref="SubTypeFieldFamily" /> objects
        /// </summary>
        [JsonIgnore]
        public IImmutableList<SubTypeFieldFamily> FieldFamilyRefs => EntityRegistry
            .GetFieldFamilyRefsByFieldFamilyName(FieldFamilyName);

        /// <summary>
        /// The set of Child <see cref="Relationship" /> objects
        /// </summary>
        [JsonIgnore]
        public IImmutableList<Relationship> ChildRelationships => EntityRegistry
            .ModelRegistry
            .GetChildRelationshipsByChildEntityNameParentFieldFamilyName(EntityName, FieldFamilyName);

        /// <summary>
        /// The set of Parent <see cref="Relationship" /> objects
        /// </summary>
        [JsonIgnore]
        public IImmutableList<Relationship> ParentRelationships => EntityRegistry
            .ModelRegistry
            .GetParentRelationshipsByParentEntityNameChildFieldFamilyName(EntityName, FieldFamilyName);

        #endregion
    }
}
