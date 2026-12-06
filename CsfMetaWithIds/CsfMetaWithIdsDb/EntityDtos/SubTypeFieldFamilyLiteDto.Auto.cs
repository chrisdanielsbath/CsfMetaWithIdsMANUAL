/****************************
 * SubTypeFieldFamilyLiteDto.Auto.cs
 ****************************/
using System;
using System.Runtime.Serialization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EntityDtos
{
    /// <summary>
    /// An association between a Sub Type and a Field Family
    /// </summary>
    [DataContract]
    public partial class SubTypeFieldFamilyLiteDto
    {

        #region Instance Properties

        /// <summary>
        /// The ID the Sub Type/Field Family combination
        /// NOTE: This is a persistence-only identifier.
        /// A nullable data type has been chosen, with the intention that the property value should be omitted
        /// when calling 'create' methods.
        /// </summary>
        [DataMember]
        public int? SubTypeFieldFamilyId { get; set; }

        /// <summary>
        /// The ID the Sub Type
        /// </summary>
        [DataMember]
        public int SubTypeId { get; set; }

        /// <summary>
        /// The ID the Field Family
        /// </summary>
        [DataMember]
        public int FieldFamilyId { get; set; }

        /// <summary>
        /// The sequence number that determines the sort order of the current item within lists or collections
        /// </summary>
        [DataMember]
        public int SubTypeFieldFamilySeqNo { get; set; }

        /// <summary>
        /// The associated <see cref="SubTypeLiteDto" /> object
        /// </summary>
        [DataMember]
        public SubTypeLiteDto SubType { get; set; }

        /// <summary>
        /// The associated <see cref="FieldFamilyLiteDto" /> object
        /// </summary>
        [DataMember]
        public FieldFamilyLiteDto FieldFamily { get; set; }

        #endregion
    }
}
