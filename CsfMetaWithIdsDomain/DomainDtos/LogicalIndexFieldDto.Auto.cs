/****************************
 * LogicalIndexFieldDto.Auto.cs
 ****************************/
using System;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using CsfMetaWithIds.DomainDtos.JsonConverters;

namespace CsfMetaWithIds.DomainDtos
{
    /// <summary>
    /// A field that appears within the logical variant of an Index in order to help consumers to find particular records
    /// </summary>
    [DataContract]
    [JsonConverter(typeof(LogicalIndexFieldDtoJsonConverter))]
    public partial class LogicalIndexFieldDto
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
