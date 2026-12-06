/****************************
 * EntityIncludePathJsonConverter.Auto.cs
 ****************************/
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CsfMetaWithIds.Blueprint.JsonConverters
{
    /// <summary>
    /// Json Converter used to serialise and deserialise EntityIncludePath blueprint objects
    /// </summary>
    public partial class EntityIncludePathJsonConverter
        : JsonConverter<EntityIncludePath>
    {

        #region Instance Methods
        public override EntityIncludePath Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            string includePath = reader.GetString();
            return new EntityIncludePath
            {
                IncludePath = includePath
            };
        }
        public override void Write(
            Utf8JsonWriter writer,
            EntityIncludePath value,
            JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.IncludePath);
        }

        #endregion
    }
}
