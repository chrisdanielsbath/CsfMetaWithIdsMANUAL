/****************************
 * SubTypeDto.Auto.cs
 ****************************/
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

namespace CsfMetaWithIds.DomainDtos
{
    /// <summary>
    /// A specialised sub type of an entity
    /// </summary>
    [DataContract]
    public partial class SubTypeDto
    {

        #region Instance Properties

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
        /// The set of child <see cref="SubTypeFieldFamilyDto" /> objects
        /// </summary>
        [DataMember]
        public List<SubTypeFieldFamilyDto> SubTypeFieldFamilies { get; set; }

        #endregion
    }
}
