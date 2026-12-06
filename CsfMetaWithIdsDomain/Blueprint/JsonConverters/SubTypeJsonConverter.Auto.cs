/****************************
 * SubTypeJsonConverter.Auto.cs
 ****************************/
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CsfMetaWithIds.Blueprint.JsonConverters
{
    /// <summary>
    /// Json Converter used to serialise and deserialise SubType blueprint objects
    /// </summary>
    public partial class SubTypeJsonConverter
        : JsonConverter<SubType>
    {

        #region Instance Methods
        public override SubType Read(
            ref Utf8JsonReader reader, 
            Type typeToConvert, 
            JsonSerializerOptions options)
        {
            string subTypeName = reader.GetString();
            return new SubType
            {
                SubTypeName = subTypeName
            };
        }
        public override void Write(
            Utf8JsonWriter writer, 
            SubType value, 
            JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.SubTypeName);
        }

        #endregion
    }
}
