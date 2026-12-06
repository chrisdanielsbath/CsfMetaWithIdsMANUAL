/****************************
 * LogicalIndexFieldJsonConverter.Auto.cs
 ****************************/
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CsfMetaWithIds.Blueprint.JsonConverters
{
    /// <summary>
    /// Json Converter used to serialise and deserialise LogicalIndexField blueprint objects
    /// </summary>
    public partial class LogicalIndexFieldJsonConverter
        : JsonConverter<LogicalIndexField>
    {

        #region Instance Methods
        public override LogicalIndexField Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            string fieldName = reader.GetString();
            return new LogicalIndexField
            {
                FieldName = fieldName
            };
        }
        public override void Write(
            Utf8JsonWriter writer,
            LogicalIndexField value,
            JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.FieldName);
        }

        #endregion
    }
}
