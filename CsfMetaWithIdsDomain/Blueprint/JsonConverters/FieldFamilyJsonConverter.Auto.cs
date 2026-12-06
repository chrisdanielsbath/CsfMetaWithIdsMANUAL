/****************************
 * FieldFamilyJsonConverter.Auto.cs
 ****************************/
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CsfMetaWithIds.Blueprint.JsonConverters
{
    /// <summary>
    /// Json Converter used to serialise and deserialise FieldFamily blueprint objects
    /// </summary>
    public partial class FieldFamilyJsonConverter
        : JsonConverter<FieldFamily>
    {

        #region Instance Methods
        public override FieldFamily Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            string fieldFamilyName = reader.GetString();
            return new FieldFamily
            {
                FieldFamilyName = fieldFamilyName
            };
        }
        public override void Write(
            Utf8JsonWriter writer,
            FieldFamily value,
            JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.FieldFamilyName);
        }

        #endregion
    }
}
