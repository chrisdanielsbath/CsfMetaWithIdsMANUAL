/****************************
 * IndexFieldDto.Auto.cs
 ****************************/
using System;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using CsfMetaWithIds.DomainDtos.JsonConverters;

namespace CsfMetaWithIds.DomainDtos
{
    /// <summary>
    /// A field that appears within an Index in order to help consumers to find particular records
    /// </summary>
    [DataContract]
    [JsonConverter(typeof(IndexFieldDtoJsonConverter))]
    public partial class IndexFieldDto
    {

        #region Instance Properties

        /// <summary>
        /// The name of the Field
        /// </summary>
        [DataMember]
        public string FieldName { get; set; }

        #endregion
    }
}
