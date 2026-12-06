/****************************
 * SubTypeFieldFamilyDto.Auto.cs
 ****************************/
using System;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using CsfMetaWithIds.DomainDtos.JsonConverters;

namespace CsfMetaWithIds.DomainDtos
{
    /// <summary>
    /// An association between a Sub Type and a Field Family
    /// </summary>
    [DataContract]
    [JsonConverter(typeof(SubTypeFieldFamilyDtoJsonConverter))]
    public partial class SubTypeFieldFamilyDto
    {

        #region Instance Properties

        /// <summary>
        /// The name of the Field Family
        /// </summary>
        [DataMember]
        public string FieldFamilyName { get; set; }

        #endregion
    }
}
