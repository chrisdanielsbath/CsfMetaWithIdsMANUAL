/****************************
 * IndexFieldDtoJsonConverter.Auto.cs
 ****************************/
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CsfMetaWithIds.DomainDtos.JsonConverters
{
    /// <summary>
    /// Json Converter used to serialise and deserialise IndexField domain DTOs
    /// </summary>
    public partial class IndexFieldDtoJsonConverter
        : JsonConverter<IndexFieldDto>
    {

        #region Instance Methods
        public override IndexFieldDto Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            string fieldName = reader.GetString();
            return new IndexFieldDto
            {
                FieldName = fieldName
            };
        }
        public override void Write(
            Utf8JsonWriter writer,
            IndexFieldDto value,
            JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.FieldName);
        }

        #endregion
    }
}
