/****************************
 * EntityIncludePathDtoJsonConverter.Auto.cs
 ****************************/
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CsfMetaWithIds.DomainDtos.JsonConverters
{
    /// <summary>
    /// Json Converter used to serialise and deserialise EntityIncludePath domain DTOs
    /// </summary>
    public partial class EntityIncludePathDtoJsonConverter
        : JsonConverter<EntityIncludePathDto>
    {

        #region Instance Methods
        public override EntityIncludePathDto Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            string includePath = reader.GetString();
            return new EntityIncludePathDto
            {
                IncludePath = includePath
            };
        }
        public override void Write(
            Utf8JsonWriter writer,
            EntityIncludePathDto value,
            JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.IncludePath);
        }

        #endregion
    }
}
