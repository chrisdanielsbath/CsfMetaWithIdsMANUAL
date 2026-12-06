/****************************
 * LogicalBusinessIndexFieldJsonConverter.Auto.cs
 ****************************/
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CsfMetaWithIds.Blueprint.JsonConverters
{
    /// <summary>
    /// Json Converter used to serialise and deserialise LogicalBusinessIndexField blueprint objects
    /// </summary>
    public partial class LogicalBusinessIndexFieldJsonConverter
        : JsonConverter<LogicalBusinessIndexField>
    {

        #region Instance Methods
        public override LogicalBusinessIndexField Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            string fieldName = reader.GetString();
            return new LogicalBusinessIndexField
            {
                FieldName = fieldName
            };
        }
        public override void Write(
            Utf8JsonWriter writer,
            LogicalBusinessIndexField value,
            JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.FieldName);
        }

        #endregion
    }
}
