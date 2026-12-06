/****************************
 * IndexDto.Auto.cs
 ****************************/
using System;
using System.Runtime.Serialization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EntityDtos
{
    /// <summary>
    /// An index that makes it easier to find a given record or subset of records within the overall set of records that share the same class (i.e. within a given Entity)
    /// </summary>
    [DataContract]
    public partial class IndexDto
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the Index
        /// NOTE: This is a persistence-only identifier.
        /// A nullable data type has been chosen, with the intention that the property value should be omitted
        /// when calling 'create' methods.
        /// </summary>
        [DataMember]
        public int? IndexId { get; set; }

        /// <summary>
        /// The ID of the Entity
        /// </summary>
        [DataMember]
        public int EntityId { get; set; }

        /// <summary>
        /// The name of the index
        /// </summary>
        [DataMember]
        public string IndexName { get; set; }

        /// <summary>
        /// The name of the database index
        /// </summary>
        [DataMember]
        public string DbIndexName { get; set; }

        /// <summary>
        /// The type of index
        /// </summary>
        [DataMember]
        public string IndexType { get; set; }

        /// <summary>
        /// The associated <see cref="EntityLiteDto" /> object
        /// </summary>
        [DataMember]
        public EntityLiteDto Entity { get; set; }

        #endregion
    }
}
