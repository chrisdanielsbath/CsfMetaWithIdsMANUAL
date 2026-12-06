/****************************
 * LogicalIndexFieldDtoJsonConverter.Auto.cs
 ****************************/
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CsfMetaWithIds.DomainDtos.JsonConverters
{
    /// <summary>
    /// Json Converter used to serialise and deserialise LogicalIndexField domain DTOs
    /// </summary>
    public partial class LogicalIndexFieldDtoJsonConverter
        : JsonConverter<LogicalIndexFieldDto>
    {

        #region Instance Methods
        public override LogicalIndexFieldDto Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            string fieldName = reader.GetString();
            return new LogicalIndexFieldDto
            {
                FieldName = fieldName
            };
        }
        public override void Write(
            Utf8JsonWriter writer,
            LogicalIndexFieldDto value,
            JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.FieldName);
        }

        #endregion
    }
}
