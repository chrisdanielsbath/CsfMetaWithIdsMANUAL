/****************************
 * BusinessRelationshipFieldLiteDto.Auto.cs
 ****************************/
using System;
using System.Runtime.Serialization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EntityDtos
{
    /// <summary>
    /// A field that appears within the business variant of a Relationship in order to support navigation between Entities
    /// </summary>
    [DataContract]
    public partial class BusinessRelationshipFieldLiteDto
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the BusinessRelationshipField
        /// NOTE: This is a persistence-only identifier.
        /// A nullable data type has been chosen, with the intention that the property value should be omitted
        /// when calling 'create' methods.
        /// </summary>
        [DataMember]
        public int? BusinessRelationshipFieldId { get; set; }

        /// <summary>
        /// The ID of the Relationship
        /// </summary>
        [DataMember]
        public int RelationshipId { get; set; }

        /// <summary>
        /// The ID of the child Field
        /// </summary>
        [DataMember]
        public int ChildFieldId { get; set; }

        /// <summary>
        /// The ID of the Parent BusinessIndexField
        /// </summary>
        [DataMember]
        public int ParentBusinessIndexFieldId { get; set; }

        /// <summary>
        /// The associated <see cref="RelationshipLiteDto" /> object
        /// </summary>
        [DataMember]
        public RelationshipLiteDto Relationship { get; set; }

        /// <summary>
        /// The Child <see cref="FieldLiteDto" /> object
        /// </summary>
        [DataMember]
        public FieldLiteDto ChildField { get; set; }

        /// <summary>
        /// The Parent <see cref="BusinessIndexFieldLiteDto" /> object
        /// </summary>
        [DataMember]
        public BusinessIndexFieldLiteDto ParentBusinessIndexField { get; set; }

        #endregion
    }
}
