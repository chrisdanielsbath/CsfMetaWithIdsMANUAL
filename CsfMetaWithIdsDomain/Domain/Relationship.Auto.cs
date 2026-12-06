/****************************
 * Relationship.Auto.cs
 ****************************/
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using CsfMetaWithIds.DomainRegistryClasses;

namespace CsfMetaWithIds.Domain
{
    /// <summary>
    /// A relationship that exists between two classes of record (i.e. between two Entities)
    /// </summary>
    [DataContract]
    [DebuggerDisplay("Relationship: {RelationshipName}")]
    public partial class Relationship
    {

        #region Constructors
        public Relationship()
        {
            RelationshipRegistry = new RelationshipRegistry(this);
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
        /// The name of the Relationship
        /// </summary>
        [DataMember]
        public string RelationshipName { get; set; }

        /// <summary>
        /// The name of the database foreign key constraint that represents the relationship
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string DbForeignKeyName { get; set; }

        /// <summary>
        /// The name that is used to describe the collection of child entities
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string ChildCollectionName { get; set; }

        /// <summary>
        /// The name of a single item within the collection of child entities
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string ChildItemName { get; set; }

        /// <summary>
        /// The sequence number of the property (of the parent entity) which returns the child entity or the collection of child entities
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public int? ChildPropertySeq { get; set; }

        /// <summary>
        /// The description of the property (of the parent entity) which is used to access the child entity or the collection of child entities
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string ChildPropertyDescription { get; set; }

        /// <summary>
        /// The verb phrase that should appear in statements of the form 'A [parent entity] [VERB PHRASE] [a child entity | a number of child entities]'
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string ChildVerbPhrase { get; set; }

        /// <summary>
        /// The qualifier that should appear in statements of the form 'A [parent entity] [verb phrase] [a | a number of] [QUALIFIER] [child entity | child entities]'
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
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
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string ParentPropertyName { get; set; }

        /// <summary>
        /// The description of the property (of the child entity) which returns the parent entity
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string ParentPropertyDescription { get; set; }

        /// <summary>
        /// The sequence number of the property (of the child entity) which returns the parent entity
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public int? ParentPropertySeq { get; set; }

        /// <summary>
        /// The verb phrase that should appear in statements of the form 'A [child entity] [VERB PHRASE] a [parent entity]'
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string ParentVerbPhrase { get; set; }

        /// <summary>
        /// The qualifier that should appear in statements of the form 'A [child entity] [verb phrase] a [parent entity] (as a [QUALIFIER] [parent entity])'
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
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
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string GrandparentQualifier { get; set; }

        /// <summary>
        /// The type of relationship to be used within conceptual models
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string ConceptualRelationshipType { get; set; }

        /// <summary>
        /// Reflects whether the identifying properties of the parent object should be propagated down the object hierarchy
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public bool? IsPropagating { get; set; }

        /// <summary>
        /// The minimum permissible number of occurrences of the child Entity
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public int? MinOccurrences { get; set; }

        /// <summary>
        /// The maximum permissible number of occurrences of the child Entity
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public int? MaxOccurrences { get; set; }

        /// <summary>
        /// The type of control that should be used when collecting data for this field
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string SelectorType { get; set; }

        /// <summary>
        /// The detailed manner in which the relationship is expressed within hierarchical structures such as XML documents or JSON documents
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public string RelationshipType { get; set; }

        /// <summary>
        /// Reflects whether an explicit complex xml element should be used to represent the collection as a whole, within XML renditions
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public bool? OutputExplicitXmlCollectionElement { get; set; }

        /// <summary>
        /// The set of child <see cref="RelationshipField" /> objects
        /// </summary>
        [DataMember]
        public IList<RelationshipField> RelationshipFields => RelationshipRegistry.RelationshipFields;

        /// <summary>
        /// The set of child <see cref="LogicalRelationshipField" /> objects
        /// </summary>
        [DataMember]
        public IList<LogicalRelationshipField> LogicalRelationshipFields => RelationshipRegistry.LogicalRelationshipFields;

        /// <summary>
        /// The set of child <see cref="LogicalBusinessRelationshipField" /> objects
        /// </summary>
        [DataMember]
        public IList<LogicalBusinessRelationshipField> LogicalBusinessRelationshipFields => RelationshipRegistry.LogicalBusinessRelationshipFields;

        /// <summary>
        /// The set of child <see cref="BusinessRelationshipField" /> objects
        /// </summary>
        [DataMember]
        public IList<BusinessRelationshipField> BusinessRelationshipFields => RelationshipRegistry.BusinessRelationshipFields;

        #endregion

        #region Instance Methods

        /// <summary>
        /// Returns a string value to represent the Relationship,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return RelationshipName;
        }

        /// <summary>
        /// Links the Relationship to the parent Model and recurses in order to link up child objects similarly
        /// </summary>
        /// <param name="model"></param>
        public void Fixup(Model model)
        {
            Model = model;
            RelationshipRegistry.ModelRegistry = model.ModelRegistry;
            foreach (RelationshipField r in RelationshipFields)
            {
                r.Fixup(this);
            }
            foreach (LogicalRelationshipField l in LogicalRelationshipFields)
            {
                l.Fixup(this);
            }
            foreach (LogicalBusinessRelationshipField l in LogicalBusinessRelationshipFields)
            {
                l.Fixup(this);
            }
            foreach (BusinessRelationshipField b in BusinessRelationshipFields)
            {
                b.Fixup(this);
            }
        }

        #endregion

        #region Navigation Properties

        /// <summary>
        /// The registry that manages the child objects owned by the Relationship
        /// </summary>
        internal RelationshipRegistry RelationshipRegistry { get; }

        /// <summary>
        /// The associated <see cref="Model" /> object
        /// </summary>
        [JsonIgnore]
        public Model Model { get; private set; }

        /// <summary>
        /// The Child <see cref="Entity" /> object
        /// </summary>
        [JsonIgnore]
        public Entity ChildEntity => RelationshipRegistry
            .ModelRegistry
            .FindEntityByEntityName(ChildEntityName);

        /// <summary>
        /// The Parent <see cref="Entity" /> object
        /// </summary>
        [JsonIgnore]
        public Entity ParentEntity => RelationshipRegistry
            .ModelRegistry
            .FindEntityByEntityName(ParentEntityName);

        /// <summary>
        /// The Parent <see cref="Index" /> object
        /// </summary>
        [JsonIgnore]
        public Index ParentIndex => RelationshipRegistry
            .ModelRegistry
            .FindEntityByEntityName(ParentEntityName)
            .EntityRegistry
            .FindIndexByIndexName(ParentIndexName);

        /// <summary>
        /// The Child <see cref="FieldFamily" /> object
        /// </summary>
        [JsonIgnore]
        public FieldFamily ChildFieldFamily => RelationshipRegistry
            .ModelRegistry
            .FindEntityByEntityName(ParentEntityName)
            .EntityRegistry
            .FindFieldFamilyByFieldFamilyName(ChildFieldFamilyName);

        /// <summary>
        /// The Parent <see cref="FieldFamily" /> object
        /// </summary>
        [JsonIgnore]
        public FieldFamily ParentFieldFamily => RelationshipRegistry
            .ModelRegistry
            .FindEntityByEntityName(ChildEntityName)
            .EntityRegistry
            .FindFieldFamilyByFieldFamilyName(ParentFieldFamilyName);

        #endregion
    }
}
