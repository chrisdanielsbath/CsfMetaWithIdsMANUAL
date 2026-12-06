/****************************
 * Entity.Auto.cs
 ****************************/
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using CsfMetaWithIds.DomainRegistryClasses;

namespace CsfMetaWithIds.Domain
{
    /// <summary>
    /// A class with a set of properties that makes it suitable to represent a particular class of real-world object
    /// </summary>
    [DataContract]
    [DebuggerDisplay("Entity: {EntityName}")]
    public partial class Entity
    {

        #region Constructors
        public Entity()
        {
            EntityRegistry = new EntityRegistry(this);
        }

        #endregion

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
        /// </summary>
        [DataMember]
        public string EntityName { get; set; }

        /// <summary>
        /// The name of the database schema
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string DbSchemaName { get; set; }

        /// <summary>
        /// The name of the database table
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string DbTableName { get; set; }

        /// <summary>
        /// The definition that describes one instance of the entity, typically starting with one of the words 'A', 'An' or 'Reflects'
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string EntityDescription { get; set; }

        /// <summary>
        /// Reflects whether the entity represents a object within a collection of objects
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public bool? IsCollectionItem { get; set; }

        /// <summary>
        /// The .NET expression that should be used to derive a string represenatation of the entity, optionally involving the string {x.} as a placeholder for the entity itself
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string ToStringExpression { get; set; }

        /// <summary>
        /// Reflects whether instances of the entity can be created by end users
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public bool? IsCreatable { get; set; }

        /// <summary>
        /// Reflects whether instances of the item can be updated by end users
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public bool? IsUpdatable { get; set; }

        /// <summary>
        /// Reflects whether instances of the entity can be deleted by end users
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public bool? IsDeletable { get; set; }

        /// <summary>
        /// The set of child <see cref="EntityIncludePath" /> objects
        /// </summary>
        [DataMember]
        public IList<EntityIncludePath> Includes => EntityRegistry.Includes;

        /// <summary>
        /// The set of child <see cref="FieldFamily" /> objects
        /// </summary>
        [DataMember]
        public IList<FieldFamily> FieldFamilies => EntityRegistry.FieldFamilies;

        /// <summary>
        /// The set of child <see cref="SubType" /> objects
        /// </summary>
        [DataMember]
        public IList<SubType> SubTypes => EntityRegistry.SubTypes;

        /// <summary>
        /// The set of child <see cref="Field" /> objects
        /// </summary>
        [DataMember]
        public IList<Field> Fields => EntityRegistry.Fields;

        /// <summary>
        /// The set of child <see cref="Index" /> objects
        /// </summary>
        [DataMember]
        public IList<Index> Indexes => EntityRegistry.Indexes;

        #endregion

        #region Instance Methods

        /// <summary>
        /// Returns a string value to represent the Entity,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return EntityName;
        }

        /// <summary>
        /// Links the Entity to the parent Model and recurses in order to link up child objects similarly
        /// </summary>
        /// <param name="model"></param>
        public void Fixup(Model model)
        {
            Model = model;
            EntityRegistry.ModelRegistry = model.ModelRegistry;
            foreach (EntityIncludePath e in Includes)
            {
                e.Fixup(this);
            }
            foreach (FieldFamily f in FieldFamilies)
            {
                f.Fixup(this);
            }
            foreach (SubType s in SubTypes)
            {
                s.Fixup(this);
            }
            foreach (Field f in Fields)
            {
                f.Fixup(this);
            }
            foreach (Index i in Indexes)
            {
                i.Fixup(this);
            }
        }

        #endregion

        #region Navigation Properties

        /// <summary>
        /// The registry that manages the child objects owned by the Entity
        /// </summary>
        internal EntityRegistry EntityRegistry { get; }

        /// <summary>
        /// The associated <see cref="Model" /> object
        /// </summary>
        [JsonIgnore]
        public Model Model { get; private set; }

        /// <summary>
        /// The set of Parent <see cref="Relationship" /> objects
        /// </summary>
        [JsonIgnore]
        public IImmutableList<Relationship> ParentRelationships => EntityRegistry
            .ModelRegistry
            .GetParentRelationshipsByChildEntityName(EntityName);

        /// <summary>
        /// The set of Child <see cref="Relationship" /> objects
        /// </summary>
        [JsonIgnore]
        public IImmutableList<Relationship> ChildRelationships => EntityRegistry
            .ModelRegistry
            .GetChildRelationshipsByParentEntityName(EntityName);

        #endregion
    }
}
