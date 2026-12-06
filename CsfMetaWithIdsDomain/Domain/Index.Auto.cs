/****************************
 * Index.Auto.cs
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
    /// An index that makes it easier to find a given record or subset of records within the overall set of records that share the same class (i.e. within a given Entity)
    /// </summary>
    [DataContract]
    [DebuggerDisplay("Index: {IndexName}")]
    public partial class Index
    {

        #region Constructors
        public Index()
        {
            IndexRegistry = new IndexRegistry(this);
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
        /// </summary>
        [DataMember]
        public string IndexName { get; set; }

        /// <summary>
        /// The name of the database index
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string DbIndexName { get; set; }

        /// <summary>
        /// The type of index
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string IndexType { get; set; }

        /// <summary>
        /// The set of child <see cref="IndexField" /> objects
        /// </summary>
        [DataMember]
        public IList<IndexField> IndexFields => IndexRegistry.IndexFields;

        /// <summary>
        /// The set of child <see cref="LogicalIndexField" /> objects
        /// </summary>
        [DataMember]
        public IList<LogicalIndexField> LogicalIndexFields => IndexRegistry.LogicalIndexFields;

        /// <summary>
        /// The set of child <see cref="LogicalBusinessIndexField" /> objects
        /// </summary>
        [DataMember]
        public IList<LogicalBusinessIndexField> LogicalBusinessFields => IndexRegistry.LogicalBusinessFields;

        /// <summary>
        /// The set of child <see cref="BusinessIndexField" /> objects
        /// </summary>
        [DataMember]
        public IList<BusinessIndexField> BusinessFields => IndexRegistry.BusinessFields;

        #endregion

        #region Instance Methods

        /// <summary>
        /// Returns a string value to represent the Index,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return IndexName;
        }

        /// <summary>
        /// Links the Index to the parent Entity and recurses in order to link up child objects similarly
        /// </summary>
        /// <param name="entity"></param>
        public void Fixup(Entity entity)
        {
            Entity = entity;
            IndexRegistry.EntityRegistry = entity.EntityRegistry;
            foreach (IndexField i in IndexFields)
            {
                i.Fixup(this);
            }
            foreach (LogicalIndexField l in LogicalIndexFields)
            {
                l.Fixup(this);
            }
            foreach (LogicalBusinessIndexField l in LogicalBusinessFields)
            {
                l.Fixup(this);
            }
            foreach (BusinessIndexField b in BusinessFields)
            {
                b.Fixup(this);
            }
        }

        #endregion

        #region Navigation Properties

        /// <summary>
        /// The registry that manages the child objects owned by the Index
        /// </summary>
        internal IndexRegistry IndexRegistry { get; }

        /// <summary>
        /// The associated <see cref="Entity" /> object
        /// </summary>
        [JsonIgnore]
        public Entity Entity { get; private set; }

        /// <summary>
        /// The set of Child <see cref="Relationship" /> objects
        /// </summary>
        [JsonIgnore]
        public IImmutableList<Relationship> ChildRelationships => IndexRegistry
            .EntityRegistry
            .ModelRegistry
            .GetChildRelationshipsByParentEntityNameParentIndexName(EntityName, IndexName);

        #endregion
    }
}
