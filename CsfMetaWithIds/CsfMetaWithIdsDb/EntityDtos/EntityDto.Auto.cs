/****************************
 * EntityDto.Auto.cs
 ****************************/
using System;
using System.Runtime.Serialization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EntityDtos
{
    /// <summary>
    /// A class with a set of properties that makes it suitable to represent a particular class of real-world object
    /// </summary>
    [DataContract]
    public partial class EntityDto
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the Entity
        /// NOTE: This is a persistence-only identifier.
        /// A nullable data type has been chosen, with the intention that the property value should be omitted
        /// when calling 'create' methods.
        /// </summary>
        [DataMember]
        public int? EntityId { get; set; }

        /// <summary>
        /// The ID of the Model
        /// </summary>
        [DataMember]
        public int ModelId { get; set; }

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
        /// The associated <see cref="ModelLiteDto" /> object
        /// </summary>
        [DataMember]
        public ModelLiteDto Model { get; set; }

        #endregion
    }
}
