/****************************
 * LogicalBusinessIndexFieldDtoJsonConverter.Auto.cs
 ****************************/
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CsfMetaWithIds.DomainDtos.JsonConverters
{
    /// <summary>
    /// Json Converter used to serialise and deserialise LogicalBusinessIndexField domain DTOs
    /// </summary>
    public partial class LogicalBusinessIndexFieldDtoJsonConverter
        : JsonConverter<LogicalBusinessIndexFieldDto>
    {

        #region Instance Methods
        public override LogicalBusinessIndexFieldDto Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            string fieldName = reader.GetString();
            return new LogicalBusinessIndexFieldDto
            {
                FieldName = fieldName
            };
        }
        public override void Write(
            Utf8JsonWriter writer,
            LogicalBusinessIndexFieldDto value,
            JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.FieldName);
        }

        #endregion
    }
}
