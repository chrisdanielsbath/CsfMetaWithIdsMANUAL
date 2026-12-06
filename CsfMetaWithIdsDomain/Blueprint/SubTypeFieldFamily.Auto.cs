/****************************
 * SubTypeFieldFamily.Auto.cs
 ****************************/
using System;
using System.Diagnostics;
using System.Runtime.Serialization;
using CsfMetaWithIds.Blueprint.JsonConverters;
using CsfMetaWithIds.JsonConverters;

namespace CsfMetaWithIds.Blueprint
{
    /// <summary>
    /// An association between a Sub Type and a Field Family
    /// </summary>
    [DataContract]
    [DebuggerDisplay("SubTypeFieldFamily: {SubType.SubTypeName + \" \" + FieldFamily.FieldFamilyName}")]
    [System.Text.Json.Serialization.JsonConverter(typeof(SubTypeFieldFamilyJsonConverter))]
    [Newtonsoft.Json.JsonConverter(typeof(ScalarJsonConverter), "FieldFamilyName")]
    public partial class SubTypeFieldFamily
    {

        #region Instance Properties

        /// <summary>
        /// The ID the Sub Type/Field Family combination
        /// NOTE: This is a persistence-only identifier.
        /// A nullable data type has been chosen, with the intention that the property value should be omitted
        /// when calling 'create' methods, and wherever the underlying store does not require identifiers for nested objects.
        /// </summary>
        [DataMember]
        public int? SubTypeFieldFamilyId { get; set; }

        /// <summary>
        /// The ID of the Model
        /// </summary>
        [DataMember]
        public int ModelId { get; set; }

        /// <summary>
        /// The name of the model
        /// </summary>
        [DataMember]
        public string ModelName { get; set; }

        /// <summary>
        /// The ID of the Entity
        /// </summary>
        [DataMember]
        public int EntityId { get; set; }

        /// <summary>
        /// The name of the Entity
        /// </summary>
        [DataMember]
        public string EntityName { get; set; }

        /// <summary>
        /// The ID the Sub Type
        /// NOTE: This is a reference (or partial reference) to the entity that is normally present as the parent within the DOM.
        /// A nullable data type has been chosen, with the intention that:
        /// a) the property value should be set to null and omitted from any message in which the current entity is nested within that parent entity.
        /// b) the property value should be set to a value and included in any message in which the current entity appears elsewhere in the DOM.
        /// </summary>
        [DataMember]
        public int? SubTypeId { get; set; }

        /// <summary>
        /// The name of the Sub Type
        /// </summary>
        [DataMember]
        public string SubTypeName { get; set; }

        /// <summary>
        /// The ID the Field Family
        /// </summary>
        [DataMember]
        public int FieldFamilyId { get; set; }

        /// <summary>
        /// The name of the Field Family
        /// </summary>
        [DataMember]
        public string FieldFamilyName { get; set; }

        /// <summary>
        /// The sequence number that determines the sort order of the current item within lists or collections
        /// </summary>
        [DataMember]
        public int SubTypeFieldFamilySeqNo { get; set; }

        #endregion
    }
}
