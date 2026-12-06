/****************************
 * EnumerationMemberDto.Auto.cs
 ****************************/
using System;
using System.Runtime.Serialization;

namespace CsfMetaWithIds.DomainDtos
{
    /// <summary>
    /// An item within a constrained vocabulary
    /// </summary>
    [DataContract]
    public partial class EnumerationMemberDto
    {

        #region Instance Properties

        /// <summary>
        /// The selected value from the Enumeration, conveying a particular meaning
        /// </summary>
        [DataMember]
        public string EnumeratedValue { get; set; }

        /// <summary>
        /// The description of the Enumerated Value
        /// </summary>
        [DataMember]
        public string EnumeratedValueDescription { get; set; }

        #endregion
    }
}
