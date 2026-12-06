/****************************
 * SubTypeDto.Auto.cs
 ****************************/
using System;
using System.Runtime.Serialization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EntityDtos
{
    /// <summary>
    /// A specialised sub type of an entity
    /// </summary>
    [DataContract]
    public partial class SubTypeDto
    {

        #region Instance Properties

        /// <summary>
        /// The ID the Sub Type
        /// NOTE: This is a persistence-only identifier.
        /// A nullable data type has been chosen, with the intention that the property value should be omitted
        /// when calling 'create' methods.
        /// </summary>
        [DataMember]
        public int? SubTypeId { get; set; }

        /// <summary>
        /// The ID of the Entity
        /// </summary>
        [DataMember]
        public int EntityId { get; set; }

        /// <summary>
        /// The name of the Sub Type
        /// </summary>
        [DataMember]
        public string SubTypeName { get; set; }

        /// <summary>
        /// The sequence number that determines the sort order of the current item within lists or collections
        /// </summary>
        [DataMember]
        public int SubTypeSeqNo { get; set; }

        /// <summary>
        /// The associated <see cref="EntityLiteDto" /> object
        /// </summary>
        [DataMember]
        public EntityLiteDto Entity { get; set; }

        #endregion
    }
}
