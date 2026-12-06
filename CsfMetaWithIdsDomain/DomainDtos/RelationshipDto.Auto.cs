/****************************
 * RelationshipDto.Auto.cs
 ****************************/
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

namespace CsfMetaWithIds.DomainDtos
{
    /// <summary>
    /// A relationship that exists between two classes of record (i.e. between two Entities)
    /// </summary>
    [DataContract]
    public partial class RelationshipDto
    {

        #region Instance Properties

        /// <summary>
        /// The name of the Relationship
        /// </summary>
        [DataMember]
        public string RelationshipName { get; set; }

        /// <summary>
        /// The name of the database foreign key constraint that represents the relationship
        /// </summary>
        [DataMember]
        public string DbForeignKeyName { get; set; }

        /// <summary>
        /// The name that is used to describe the collection of child entities
        /// </summary>
        [DataMember]
        public string ChildCollectionName { get; set; }

        /// <summary>
        /// The name of a single item within the collection of child entities
        /// </summary>
        [DataMember]
        public string ChildItemName { get; set; }

        /// <summary>
        /// The sequence number of the property (of the parent entity) which returns the child entity or the collection of child entities
        /// </summary>
        [DataMember]
        public int? ChildPropertySeq { get; set; }

        /// <summary>
        /// The description of the property (of the parent entity) which is used to access the child entity or the collection of child entities
        /// </summary>
        [DataMember]
        public string ChildPropertyDescription { get; set; }

        /// <summary>
        /// The verb phrase that should appear in statements of the form 'A [parent entity] [VERB PHRASE] [a child entity | a number of child entities]'
        /// </summary>
        [DataMember]
        public string ChildVerbPhrase { get; set; }

        /// <summary>
        /// The qualifier that should appear in statements of the form 'A [parent entity] [verb phrase] [a | a number of] [QUALIFIER] [child entity | child entities]'
        /// </summary>
        [DataMember]
        public string ChildQualifier { get; set; }

        /// <summary>
        /// The name of the child Entity
        /// </summary>
        [DataMember]
        public string ChildEntityName { get; set; }

        /// <summary>
        /// The name of the property (of the child entity) which returns the parent entity
        /// </summary>
        [DataMember]
        public string ParentPropertyName { get; set; }

        /// <summary>
        /// The description of the property (of the child entity) which returns the parent entity
        /// </summary>
        [DataMember]
        public string ParentPropertyDescription { get; set; }

        /// <summary>
        /// The sequence number of the property (of the child entity) which returns the parent entity
        /// </summary>
        [DataMember]
        public int? ParentPropertySeq { get; set; }

        /// <summary>
        /// The verb phrase that should appear in statements of the form 'A [child entity] [VERB PHRASE] a [parent entity]'
        /// </summary>
        [DataMember]
        public string ParentVerbPhrase { get; set; }

        /// <summary>
        /// The qualifier that should appear in statements of the form 'A [child entity] [verb phrase] a [parent entity] (as a [QUALIFIER] [parent entity])'
        /// </summary>
        [DataMember]
        public string ParentQualifier { get; set; }

        /// <summary>
        /// The name of the parent entity
        /// </summary>
        [DataMember]
        public string ParentEntityName { get; set; }

        /// <summary>
        /// The name of the parent index
        /// </summary>
        [DataMember]
        public string ParentIndexName { get; set; }

        /// <summary>
        /// The name of the Field Family of which fields that reference the Child Entity are a member
        /// </summary>
        [DataMember]
        public string ChildFieldFamilyName { get; set; }

        /// <summary>
        /// The name of the Field Family of which fields that reference the Parent Entity are a member
        /// </summary>
        [DataMember]
        public string ParentFieldFamilyName { get; set; }

        /// <summary>
        /// The qualifier that should appear in statements of the form 'A [parent entity] [verb phrase] a [grandparent entity] (as a [QUALIFIER] [grandparent entity])'
        /// </summary>
        [DataMember]
        public string GrandparentQualifier { get; set; }

        /// <summary>
        /// The type of relationship to be used within conceptual models
        /// </summary>
        [DataMember]
        public string ConceptualRelationshipType { get; set; }

        /// <summary>
        /// Reflects whether the identifying properties of the parent object should be propagated down the object hierarchy
        /// </summary>
        [DataMember]
        public bool? IsPropagating { get; set; }

        /// <summary>
        /// The minimum permissible number of occurrences of the child Entity
        /// </summary>
        [DataMember]
        public int? MinOccurrences { get; set; }

        /// <summary>
        /// The maximum permissible number of occurrences of the child Entity
        /// </summary>
        [DataMember]
        public int? MaxOccurrences { get; set; }

        /// <summary>
        /// The type of control that should be used when collecting data for this field
        /// </summary>
        [DataMember]
        public string SelectorType { get; set; }

        /// <summary>
        /// The detailed manner in which the relationship is expressed within hierarchical structures such as XML documents or JSON documents
        /// </summary>
        [DataMember]
        public string RelationshipType { get; set; }

        /// <summary>
        /// Reflects whether an explicit complex xml element should be used to represent the collection as a whole, within XML renditions
        /// </summary>
        [DataMember]
        public bool? OutputExplicitXmlCollectionElement { get; set; }

        /// <summary>
        /// The set of child <see cref="RelationshipFieldDto" /> objects
        /// </summary>
        [DataMember]
        public List<RelationshipFieldDto> RelationshipFields { get; set; }

        /// <summary>
        /// The set of child <see cref="LogicalRelationshipFieldDto" /> objects
        /// </summary>
        [DataMember]
        public List<LogicalRelationshipFieldDto> LogicalRelationshipFields { get; set; }

        /// <summary>
        /// The set of child <see cref="LogicalBusinessRelationshipFieldDto" /> objects
        /// </summary>
        [DataMember]
        public List<LogicalBusinessRelationshipFieldDto> LogicalBusinessRelationshipFields { get; set; }

        /// <summary>
        /// The set of child <see cref="BusinessRelationshipFieldDto" /> objects
        /// </summary>
        [DataMember]
        public List<BusinessRelationshipFieldDto> BusinessRelationshipFields { get; set; }

        #endregion
    }
}
