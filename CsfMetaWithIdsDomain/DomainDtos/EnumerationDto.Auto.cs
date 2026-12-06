/****************************
 * EnumerationDto.Auto.cs
 ****************************/
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

namespace CsfMetaWithIds.DomainDtos
{
    /// <summary>
    /// A constrained vocabulary in which each value conveys a particular meaning
    /// </summary>
    [DataContract]
    public partial class EnumerationDto
    {

        #region Instance Properties

        /// <summary>
        /// The name of the Enumeration, identifying a set of enumerated values
        /// </summary>
        [DataMember]
        public string EnumerationName { get; set; }

        /// <summary>
        /// The description of the Enumeration
        /// </summary>
        [DataMember]
        public string EnumerationDescription { get; set; }

        /// <summary>
        /// The name of the Data Type
        /// </summary>
        [DataMember]
        public string DataTypeName { get; set; }

        /// <summary>
        /// The set of child <see cref="EnumerationMemberDto" /> objects
        /// </summary>
        [DataMember]
        public List<EnumerationMemberDto> EnumeratedValues { get; set; }

        #endregion
    }
}
