/****************************
 * EntityDto.Auto.cs
 ****************************/
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

namespace CsfMetaWithIds.DomainDtos
{
    /// <summary>
    /// A class with a set of properties that makes it suitable to represent a particular class of real-world object
    /// </summary>
    [DataContract]
    public partial class EntityDto
    {

        #region Instance Properties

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
        /// The set of child <see cref="EntityIncludePathDto" /> objects
        /// </summary>
        [DataMember]
        public List<EntityIncludePathDto> Includes { get; set; }

        /// <summary>
        /// The set of child <see cref="FieldFamilyDto" /> objects
        /// </summary>
        [DataMember]
        public List<FieldFamilyDto> FieldFamilies { get; set; }

        /// <summary>
        /// The set of child <see cref="SubTypeDto" /> objects
        /// </summary>
        [DataMember]
        public List<SubTypeDto> SubTypes { get; set; }

        /// <summary>
        /// The set of child <see cref="FieldDto" /> objects
        /// </summary>
        [DataMember]
        public List<FieldDto> Fields { get; set; }

        /// <summary>
        /// The set of child <see cref="IndexDto" /> objects
        /// </summary>
        [DataMember]
        public List<IndexDto> Indexes { get; set; }

        #endregion
    }
}
