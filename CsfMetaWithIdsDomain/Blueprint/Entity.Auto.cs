/****************************
 * Entity.Auto.cs
 ****************************/
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace CsfMetaWithIds.Blueprint
{
    /// <summary>
    /// A class with a set of properties that makes it suitable to represent a particular class of real-world object
    /// </summary>
    [DataContract]
    [DebuggerDisplay("Entity: {EntityName}")]
    public partial class Entity
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the Entity
        /// NOTE: This is a persistence-only identifier.
        /// A nullable data type has been chosen, with the intention that the property value should be omitted
        /// when calling 'create' methods, and wherever the underlying store does not require identifiers for nested objects.
        /// </summary>
        [DataMember]
        public int? EntityId { get; set; }

        /// <summary>
        /// The ID of the Model
        /// NOTE: This is a reference (or partial reference) to the entity that is normally present as the parent within the DOM.
        /// A nullable data type has been chosen, with the intention that:
        /// a) the property value should be set to null and omitted from any message in which the current entity is nested within that parent entity.
        /// b) the property value should be set to a value and included in any message in which the current entity appears elsewhere in the DOM.
        /// </summary>
        [DataMember]
        public int? ModelId { get; set; }

        /// <summary>
        /// The name of the model
        /// </summary>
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
        [DataMember]
        public string DbSchemaName { get; set; }

        /// <summary>
        /// The name of the database table
        /// </summary>
        [DataMember]
        public string DbTableName { get; set; }

        /// <summary>
        /// The definition that describes one instance of the entity, typically starting with one of the words 'A', 'An' or 'Reflects'
        /// </summary>
        [DataMember]
        public string EntityDescription { get; set; }

        /// <summary>
        /// Reflects whether the entity represents a object within a collection of objects
        /// </summary>
        [DataMember]
        public bool? IsCollectionItem { get; set; }

        /// <summary>
        /// The .NET expression that should be used to derive a string represenatation of the entity, optionally involving the string {x.} as a placeholder for the entity itself
        /// </summary>
        [DataMember]
        public string ToStringExpression { get; set; }

        /// <summary>
        /// Reflects whether instances of the entity can be created by end users
        /// </summary>
        [DataMember]
        public bool? IsCreatable { get; set; }

        /// <summary>
        /// Reflects whether instances of the item can be updated by end users
        /// </summary>
        [DataMember]
        public bool? IsUpdatable { get; set; }

        /// <summary>
        /// Reflects whether instances of the entity can be deleted by end users
        /// </summary>
        [DataMember]
        public bool? IsDeletable { get; set; }

        /// <summary>
        /// The set of child <see cref="EntityIncludePath" /> objects
        /// </summary>
        [DataMember]
        public List<EntityIncludePath> Includes { get; set; }

        /// <summary>
        /// The set of child <see cref="FieldFamily" /> objects
        /// </summary>
        [DataMember]
        public List<FieldFamily> FieldFamilies { get; set; }

        /// <summary>
        /// The set of child <see cref="SubType" /> objects
        /// </summary>
        [DataMember]
        public List<SubType> SubTypes { get; set; }

        /// <summary>
        /// The set of child <see cref="Field" /> objects
        /// </summary>
        [DataMember]
        public List<Field> Fields { get; set; }

        /// <summary>
        /// The set of child <see cref="Index" /> objects
        /// </summary>
        [DataMember]
        public List<Index> Indexes { get; set; }

        #endregion
    }
}
