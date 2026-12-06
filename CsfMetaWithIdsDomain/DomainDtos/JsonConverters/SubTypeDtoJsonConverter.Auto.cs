/****************************
 * SubTypeDtoJsonConverter.Auto.cs
 ****************************/
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CsfMetaWithIds.DomainDtos.JsonConverters
{
    /// <summary>
    /// Json Converter used to serialise and deserialise SubType domain DTOs
    /// </summary>
    public partial class SubTypeDtoJsonConverter
        : JsonConverter<SubTypeDto>
    {

        #region Instance Methods
        public override SubTypeDto Read(
            ref Utf8JsonReader reader, 
            Type typeToConvert, 
            JsonSerializerOptions options)
        {
            string subTypeName = reader.GetString();
            return new SubTypeDto
            {
                SubTypeName = subTypeName
            };
        }
        public override void Write(
            Utf8JsonWriter writer, 
            SubTypeDto value, 
            JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.SubTypeName);
        }

        #endregion
    }
}
