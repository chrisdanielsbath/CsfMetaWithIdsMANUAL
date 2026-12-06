/****************************
 * SubTypeFieldFamily.Auto.cs
 ****************************/
using System;
using System.Diagnostics;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using CsfMetaWithIds.Domain.JsonConverters;
using CsfMetaWithIds.JsonConverters;
using CsfMetaWithIds.DomainRegistryClasses;

namespace CsfMetaWithIds.Domain
{
    /// <summary>
    /// An association between a Sub Type and a Field Family
    /// </summary>
    [DataContract]
    [DebuggerDisplay("SubTypeFieldFamily: {SubType.SubTypeName + \" \" + FieldFamily.FieldFamilyName}")]
    [Newtonsoft.Json.JsonConverter(typeof(ScalarJsonConverter), "FieldFamilyName")]
    public partial class SubTypeFieldFamily
    {

        #region Instance Properties

        /// <summary>
        /// The name of the model
        /// NOTE: This is a reference (or partial reference) to the entity that is normally present as the parent within the DOM.
        /// A nullable data type has been chosen, with the intention that:
        /// a) the property value should be set to null and omitted from any message in which the current entity is nested within that parent entity.
        /// b) the property value should be set to a value and included in any message in which the current entity appears elsewhere in the DOM.
        /// </summary>
        [JsonIgnore]
        [DataMember]
        public string ModelName { get; set; }

        /// <summary>
        /// The name of the Entity
        /// NOTE: This is a reference (or partial reference) to the entity that is normally present as the parent within the DOM.
        /// A nullable data type has been chosen, with the intention that:
        /// a) the property value should be set to null and omitted from any message in which the current entity is nested within that parent entity.
        /// b) the property value should be set to a value and included in any message in which the current entity appears elsewhere in the DOM.
        /// </summary>
        [JsonIgnore]
        [DataMember]
        public string EntityName { get; set; }

        /// <summary>
        /// The name of the Sub Type
        /// NOTE: This is a reference (or partial reference) to the entity that is normally present as the parent within the DOM.
        /// A nullable data type has been chosen, with the intention that:
        /// a) the property value should be set to null and omitted from any message in which the current entity is nested within that parent entity.
        /// b) the property value should be set to a value and included in any message in which the current entity appears elsewhere in the DOM.
        /// </summary>
        [JsonIgnore]
        [DataMember]
        public string SubTypeName { get; set; }

        /// <summary>
        /// The name of the Field Family
        /// </summary>
        [DataMember]
        public string FieldFamilyName { get; set; }

        #endregion

        #region Instance Methods

        /// <summary>
        /// Returns a string value to represent the SubTypeFieldFamily,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return SubType.SubTypeName + " " + FieldFamily.FieldFamilyName;
        }

        /// <summary>
        /// Links the SubTypeFieldFamily to the parent SubType and recurses in order to link up child objects similarly
        /// </summary>
        /// <param name="subType"></param>
        public void Fixup(SubType subType)
        {
            SubType = subType;
            SubTypeRegistry = subType.SubTypeRegistry;
        }

        #endregion

        #region Navigation Properties

        /// <summary>
        /// The registry that manages the child objects owned by the SubType
        /// </summary>
        internal SubTypeRegistry SubTypeRegistry { get; private set; }

        /// <summary>
        /// The associated <see cref="SubType" /> object
        /// </summary>
        [JsonIgnore]
        public SubType SubType { get; private set; }

        /// <summary>
        /// The associated <see cref="FieldFamily" /> object
        /// </summary>
        [JsonIgnore]
        public FieldFamily FieldFamily => SubTypeRegistry
            .EntityRegistry
            .FindFieldFamilyByFieldFamilyName(FieldFamilyName);

        #endregion
    }
}
