/****************************
 * IndexDto.Auto.cs
 ****************************/
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

namespace CsfMetaWithIds.DomainDtos
{
    /// <summary>
    /// An index that makes it easier to find a given record or subset of records within the overall set of records that share the same class (i.e. within a given Entity)
    /// </summary>
    [DataContract]
    public partial class IndexDto
    {

        #region Instance Properties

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
        /// The set of child <see cref="IndexFieldDto" /> objects
        /// </summary>
        [DataMember]
        public List<IndexFieldDto> IndexFields { get; set; }

        /// <summary>
        /// The set of child <see cref="LogicalIndexFieldDto" /> objects
        /// </summary>
        [DataMember]
        public List<LogicalIndexFieldDto> LogicalIndexFields { get; set; }

        /// <summary>
        /// The set of child <see cref="LogicalBusinessIndexFieldDto" /> objects
        /// </summary>
        [DataMember]
        public List<LogicalBusinessIndexFieldDto> LogicalBusinessFields { get; set; }

        /// <summary>
        /// The set of child <see cref="BusinessIndexFieldDto" /> objects
        /// </summary>
        [DataMember]
        public List<BusinessIndexFieldDto> BusinessFields { get; set; }

        #endregion
    }
}
