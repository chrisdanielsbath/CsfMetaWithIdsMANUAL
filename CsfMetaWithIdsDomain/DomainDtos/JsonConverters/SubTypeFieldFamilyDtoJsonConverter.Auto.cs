/****************************
 * SubTypeFieldFamilyDtoJsonConverter.Auto.cs
 ****************************/
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CsfMetaWithIds.DomainDtos.JsonConverters
{
    /// <summary>
    /// Json Converter used to serialise and deserialise SubTypeFieldFamily domain DTOs
    /// </summary>
    public partial class SubTypeFieldFamilyDtoJsonConverter
        : JsonConverter<SubTypeFieldFamilyDto>
    {

        #region Instance Methods
        public override SubTypeFieldFamilyDto Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            string fieldFamilyName = reader.GetString();
            return new SubTypeFieldFamilyDto
            {
                FieldFamilyName = fieldFamilyName
            };
        }
        public override void Write(
            Utf8JsonWriter writer,
            SubTypeFieldFamilyDto value,
            JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.FieldFamilyName);
        }

        #endregion
    }
}
