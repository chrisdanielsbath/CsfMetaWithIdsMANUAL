/****************************
 * RelationshipFieldLiteDto.Auto.cs
 ****************************/
using System;
using System.Runtime.Serialization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EntityDtos
{
    /// <summary>
    /// A field that appears within a Relationship in order to support navigation between Entities
    /// </summary>
    [DataContract]
    public partial class RelationshipFieldLiteDto
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the Relationship Field
        /// NOTE: This is a persistence-only identifier.
        /// A nullable data type has been chosen, with the intention that the property value should be omitted
        /// when calling 'create' methods.
        /// </summary>
        [DataMember]
        public int? RelationshipFieldId { get; set; }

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
        /// The ID of the parent Index Field
        /// </summary>
        [DataMember]
        public int ParentIndexFieldId { get; set; }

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
        /// The Parent <see cref="IndexFieldLiteDto" /> object
        /// </summary>
        [DataMember]
        public IndexFieldLiteDto ParentIndexField { get; set; }

        #endregion
    }
}
