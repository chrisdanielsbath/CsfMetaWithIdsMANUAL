/****************************
 * EntityIncludePathDto.Auto.cs
 ****************************/
using System;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using CsfMetaWithIds.DomainDtos.JsonConverters;

namespace CsfMetaWithIds.DomainDtos
{
    /// <summary>
    /// A Linq expression, starting from the current entity, that defines an item to be hydrated when hydrating the current entity
    /// </summary>
    [DataContract]
    [JsonConverter(typeof(EntityIncludePathDtoJsonConverter))]
    public partial class EntityIncludePathDto
    {

        #region Instance Properties

        /// <summary>
        /// The Linq expression, starting from the current entity, that defines an item to be hydrated when hydrating the current entity, starting with the string {x.} as a placeholder for the current entity
        /// </summary>
        [DataMember]
        public string IncludePath { get; set; }

        #endregion
    }
}
