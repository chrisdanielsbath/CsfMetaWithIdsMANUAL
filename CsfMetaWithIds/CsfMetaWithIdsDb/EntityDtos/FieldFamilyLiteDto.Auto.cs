/****************************
 * FieldFamilyLiteDto.Auto.cs
 ****************************/
using System;
using System.Runtime.Serialization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EntityDtos
{
    /// <summary>
    /// A family of fields within an entity
    /// </summary>
    [DataContract]
    public partial class FieldFamilyLiteDto
    {

        #region Instance Properties

        /// <summary>
        /// The ID the Field Family
        /// NOTE: This is a persistence-only identifier.
        /// A nullable data type has been chosen, with the intention that the property value should be omitted
        /// when calling 'create' methods.
        /// </summary>
        [DataMember]
        public int? FieldFamilyId { get; set; }

        /// <summary>
        /// The ID of the Entity
        /// </summary>
        [DataMember]
        public int EntityId { get; set; }

        /// <summary>
        /// The name of the Field Family
        /// </summary>
        [DataMember]
        public string FieldFamilyName { get; set; }

        /// <summary>
        /// The sequence number that determines the sort order of the current item within lists or collections
        /// </summary>
        [DataMember]
        public int FieldFamilySeqNo { get; set; }

        /// <summary>
        /// The associated <see cref="EntityLiteDto" /> object
        /// </summary>
        [DataMember]
        public EntityLiteDto Entity { get; set; }

        #endregion
    }
}
