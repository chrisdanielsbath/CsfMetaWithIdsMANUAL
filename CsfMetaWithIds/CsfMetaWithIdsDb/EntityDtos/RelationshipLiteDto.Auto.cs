/****************************
 * RelationshipLiteDto.Auto.cs
 ****************************/
using System;
using System.Runtime.Serialization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EntityDtos
{
    /// <summary>
    /// A relationship that exists between two classes of record (i.e. between two Entities)
    /// </summary>
    [DataContract]
    public partial class RelationshipLiteDto
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the Relationship
        /// NOTE: This is a persistence-only identifier.
        /// A nullable data type has been chosen, with the intention that the property value should be omitted
        /// when calling 'create' methods.
        /// </summary>
        [DataMember]
        public int? RelationshipId { get; set; }

        /// <summary>
        /// The ID of the Model
        /// </summary>
        [DataMember]
        public int ModelId { get; set; }

        /// <summary>
        /// The name of the Relationship
        /// </summary>
        [DataMember]
        public string RelationshipName { get; set; }

        /// <summary>
        /// The ID of the child Entity
        /// </summary>
        [DataMember]
        public int ChildEntityId { get; set; }

        /// <summary>
        /// The ID of the parent entity
        /// </summary>
        [DataMember]
        public int ParentEntityId { get; set; }

        /// <summary>
        /// The ID of the parent index
        /// </summary>
        [DataMember]
        public int ParentIndexId { get; set; }

        /// <summary>
        /// The ID of the Field Family of which fields that reference the Child Entity are a member
        /// </summary>
        [DataMember]
        public int ChildFieldFamilyId { get; set; }

        /// <summary>
        /// The ID of the Field Family of which fields that reference the Parent Entity are a member
        /// </summary>
        [DataMember]
        public int ParentFieldFamilyId { get; set; }

        /// <summary>
        /// The associated <see cref="ModelLiteDto" /> object
        /// </summary>
        [DataMember]
        public ModelLiteDto Model { get; set; }

        /// <summary>
        /// The Child <see cref="EntityLiteDto" /> object
        /// </summary>
        [DataMember]
        public EntityLiteDto ChildEntity { get; set; }

        /// <summary>
        /// The Parent <see cref="EntityLiteDto" /> object
        /// </summary>
        [DataMember]
        public EntityLiteDto ParentEntity { get; set; }

        /// <summary>
        /// The Parent <see cref="IndexLiteDto" /> object
        /// </summary>
        [DataMember]
        public IndexLiteDto ParentIndex { get; set; }

        /// <summary>
        /// The Child <see cref="FieldFamilyLiteDto" /> object
        /// </summary>
        [DataMember]
        public FieldFamilyLiteDto ChildFieldFamily { get; set; }

        /// <summary>
        /// The Parent <see cref="FieldFamilyLiteDto" /> object
        /// </summary>
        [DataMember]
        public FieldFamilyLiteDto ParentFieldFamily { get; set; }

        #endregion
    }
}
