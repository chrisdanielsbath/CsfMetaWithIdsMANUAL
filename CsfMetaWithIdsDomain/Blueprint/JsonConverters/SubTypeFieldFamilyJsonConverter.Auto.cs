/****************************
 * SubTypeFieldFamilyJsonConverter.Auto.cs
 ****************************/
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CsfMetaWithIds.Blueprint.JsonConverters
{
    /// <summary>
    /// Json Converter used to serialise and deserialise SubTypeFieldFamily blueprint objects
    /// </summary>
    public partial class SubTypeFieldFamilyJsonConverter
        : JsonConverter<SubTypeFieldFamily>
    {

        #region Instance Methods
        public override SubTypeFieldFamily Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            string fieldFamilyName = reader.GetString();
            return new SubTypeFieldFamily
            {
                FieldFamilyName = fieldFamilyName
            };
        }
        public override void Write(
            Utf8JsonWriter writer,
            SubTypeFieldFamily value,
            JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.FieldFamilyName);
        }

        #endregion
    }
}
