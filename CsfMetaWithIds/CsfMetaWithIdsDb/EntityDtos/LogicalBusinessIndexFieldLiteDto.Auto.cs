/****************************
 * LogicalBusinessIndexFieldLiteDto.Auto.cs
 ****************************/
using System;
using System.Runtime.Serialization;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EntityDtos
{
    /// <summary>
    /// A field that appears within the logical business variant of an Index in order to help consumers to find particular records
    /// </summary>
    [DataContract]
    public partial class LogicalBusinessIndexFieldLiteDto
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the LogicalBusinessIndexField
        /// NOTE: This is a persistence-only identifier.
        /// A nullable data type has been chosen, with the intention that the property value should be omitted
        /// when calling 'create' methods.
        /// </summary>
        [DataMember]
        public int? LogicalBusinessIndexFieldId { get; set; }

        /// <summary>
        /// The ID of the Index
        /// </summary>
        [DataMember]
        public int IndexId { get; set; }

        /// <summary>
        /// The ID of the Field
        /// </summary>
        [DataMember]
        public int FieldId { get; set; }

        /// <summary>
        /// The sequence number that determines the sort order of the current item within lists or collections
        /// </summary>
        [DataMember]
        public int SeqNo { get; set; }

        /// <summary>
        /// The associated <see cref="IndexLiteDto" /> object
        /// </summary>
        [DataMember]
        public IndexLiteDto Index { get; set; }

        /// <summary>
        /// The associated <see cref="FieldLiteDto" /> object
        /// </summary>
        [DataMember]
        public FieldLiteDto Field { get; set; }

        #endregion
    }
}
