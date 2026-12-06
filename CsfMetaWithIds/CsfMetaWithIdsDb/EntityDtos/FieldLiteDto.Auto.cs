/****************************
 * FieldLiteDto.Auto.cs
 ****************************/
using System;
using System.Runtime.Serialization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EntityDtos
{
    /// <summary>
    /// A scalar-valued property that appears within a class (i.e. within an Entity)
    /// </summary>
    [DataContract]
    public partial class FieldLiteDto
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the Field
        /// NOTE: This is a persistence-only identifier.
        /// A nullable data type has been chosen, with the intention that the property value should be omitted
        /// when calling 'create' methods.
        /// </summary>
        [DataMember]
        public int? FieldId { get; set; }

        /// <summary>
        /// The ID of the Entity
        /// </summary>
        [DataMember]
        public int EntityId { get; set; }

        /// <summary>
        /// The name of the Field
        /// </summary>
        [DataMember]
        public string FieldName { get; set; }

        /// <summary>
        /// The ID of the Domain
        /// </summary>
        [DataMember]
        public int DomainId { get; set; }

        /// <summary>
        /// The ID the Field Family
        /// </summary>
        [DataMember]
        public int? FieldFamilyId { get; set; }

        /// <summary>
        /// The associated <see cref="EntityLiteDto" /> object
        /// </summary>
        [DataMember]
        public EntityLiteDto Entity { get; set; }

        /// <summary>
        /// The associated <see cref="DomainLiteDto" /> object
        /// </summary>
        [DataMember]
        public DomainLiteDto Domain { get; set; }

        /// <summary>
        /// The associated <see cref="FieldFamilyLiteDto" /> object
        /// </summary>
        [DataMember]
        public FieldFamilyLiteDto FieldFamily { get; set; }

        #endregion
    }
}
