/****************************
 * FieldFamilyDto.Auto.cs
 ****************************/
using System;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using CsfMetaWithIds.DomainDtos.JsonConverters;

namespace CsfMetaWithIds.DomainDtos
{
    /// <summary>
    /// A family of fields within an entity
    /// </summary>
    [DataContract]
    [JsonConverter(typeof(FieldFamilyDtoJsonConverter))]
    public partial class FieldFamilyDto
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
