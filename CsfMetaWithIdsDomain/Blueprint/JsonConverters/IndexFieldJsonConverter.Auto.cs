/****************************
 * IndexFieldJsonConverter.Auto.cs
 ****************************/
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CsfMetaWithIds.Blueprint.JsonConverters
{
    /// <summary>
    /// Json Converter used to serialise and deserialise IndexField blueprint objects
    /// </summary>
    public partial class IndexFieldJsonConverter
        : JsonConverter<IndexField>
    {

        #region Instance Methods
        public override IndexField Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            string fieldName = reader.GetString();
            return new IndexField
            {
                FieldName = fieldName
            };
        }
        public override void Write(
            Utf8JsonWriter writer,
            IndexField value,
            JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.FieldName);
        }

        #endregion
    }
}
