/****************************
 * EntityIncludePathLiteDto.Auto.cs
 ****************************/
using System;
using System.Runtime.Serialization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EntityDtos
{
    /// <summary>
    /// A Linq expression, starting from the current entity, that defines an item to be hydrated when hydrating the current entity
    /// </summary>
    [DataContract]
    public partial class EntityIncludePathLiteDto
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the Include Path
        /// NOTE: This is a persistence-only identifier.
        /// A nullable data type has been chosen, with the intention that the property value should be omitted
        /// when calling 'create' methods.
        /// </summary>
        [DataMember]
        public int? EntityIncludePathId { get; set; }

        /// <summary>
        /// The ID of the Entity
        /// </summary>
        [DataMember]
        public int EntityId { get; set; }

        /// <summary>
        /// The Linq expression, starting from the current entity, that defines an item to be hydrated when hydrating the current entity, starting with the string {x.} as a placeholder for the current entity
        /// </summary>
        [DataMember]
        public string IncludePath { get; set; }

        /// <summary>
        /// The sequence number that determines the sort order of the current item within lists or collections
        /// </summary>
        [DataMember]
        public int SeqNo { get; set; }

        /// <summary>
        /// The associated <see cref="EntityLiteDto" /> object
        /// </summary>
        [DataMember]
        public EntityLiteDto Entity { get; set; }

        #endregion
    }
}
