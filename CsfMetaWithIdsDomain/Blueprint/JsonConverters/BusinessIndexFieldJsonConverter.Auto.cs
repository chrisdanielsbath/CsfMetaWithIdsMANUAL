/****************************
 * BusinessIndexFieldJsonConverter.Auto.cs
 ****************************/
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CsfMetaWithIds.Blueprint.JsonConverters
{
    /// <summary>
    /// Json Converter used to serialise and deserialise BusinessIndexField blueprint objects
    /// </summary>
    public partial class BusinessIndexFieldJsonConverter
        : JsonConverter<BusinessIndexField>
    {

        #region Instance Methods
        public override BusinessIndexField Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            string fieldName = reader.GetString();
            return new BusinessIndexField
            {
                FieldName = fieldName
            };
        }
        public override void Write(
            Utf8JsonWriter writer,
            BusinessIndexField value,
            JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.FieldName);
        }

        #endregion
    }
}
