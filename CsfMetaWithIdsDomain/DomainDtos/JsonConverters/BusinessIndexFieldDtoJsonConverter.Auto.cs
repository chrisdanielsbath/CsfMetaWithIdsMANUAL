/****************************
 * BusinessIndexFieldDtoJsonConverter.Auto.cs
 ****************************/
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CsfMetaWithIds.DomainDtos.JsonConverters
{
    /// <summary>
    /// Json Converter used to serialise and deserialise BusinessIndexField domain DTOs
    /// </summary>
    public partial class BusinessIndexFieldDtoJsonConverter
        : JsonConverter<BusinessIndexFieldDto>
    {

        #region Instance Methods
        public override BusinessIndexFieldDto Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            string fieldName = reader.GetString();
            return new BusinessIndexFieldDto
            {
                FieldName = fieldName
            };
        }
        public override void Write(
            Utf8JsonWriter writer,
            BusinessIndexFieldDto value,
            JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.FieldName);
        }

        #endregion
    }
}
