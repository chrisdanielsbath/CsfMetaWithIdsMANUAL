/****************************
 * FieldFamilyDtoJsonConverter.Auto.cs
 ****************************/
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CsfMetaWithIds.DomainDtos.JsonConverters
{
    /// <summary>
    /// Json Converter used to serialise and deserialise FieldFamily domain DTOs
    /// </summary>
    public partial class FieldFamilyDtoJsonConverter
        : JsonConverter<FieldFamilyDto>
    {

        #region Instance Methods
        public override FieldFamilyDto Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            string fieldFamilyName = reader.GetString();
            return new FieldFamilyDto
            {
                FieldFamilyName = fieldFamilyName
            };
        }
        public override void Write(
            Utf8JsonWriter writer,
            FieldFamilyDto value,
            JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.FieldFamilyName);
        }

        #endregion
    }
}
