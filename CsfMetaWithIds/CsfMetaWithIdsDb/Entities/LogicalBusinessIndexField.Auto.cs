/****************************
 * LogicalBusinessIndexField.Auto.cs
 ****************************/
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using Newtonsoft.Json;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.Entities
{
    /// <summary>
    /// A field that appears within the logical business variant of an Index in order to help consumers to find particular records
    /// </summary>
    [DebuggerDisplay("LogicalBusinessIndexField: {FieldName}")]
    public partial class LogicalBusinessIndexField
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the LogicalBusinessIndexField
        /// </summary>
        [Display(Name = "Logical Business Index Field Id")]
        public int LogicalBusinessIndexFieldId { get; set; }

        /// <summary>
        /// The ID of the Model
        /// </summary>
        [NotMapped]
        [Display(Name = "Model Id")]
        [JsonIgnore]
        public int? ModelId
        {
            get
            {
                return Index?.Entity?.ModelId;
            }
        }

        /// <summary>
        /// The name of the model
        /// </summary>
        [NotMapped]
        [Display(Name = "Model Name")]
        [MaxLength(200)]
        [JsonIgnore]
        public string ModelName
        {
            get
            {
                return Index?.Entity?.Model?.ModelName;
            }
        }

        /// <summary>
        /// The ID of the Entity
        /// </summary>
        [NotMapped]
        [Display(Name = "Entity Id")]
        [JsonIgnore]
        public int? EntityId
        {
            get
            {
                return Index?.EntityId;
            }
        }

        /// <summary>
        /// The name of the Entity
        /// </summary>
        [NotMapped]
        [Display(Name = "Entity Name")]
        [MaxLength(200)]
        [JsonIgnore]
        public string EntityName
        {
            get
            {
                return Index?.Entity?.EntityName;
            }
        }

        /// <summary>
        /// The ID of the Index
        /// </summary>
        [Required]
        [Display(Name = "Index Id")]
        [JsonIgnore]
        public int IndexId { get; set; }

        /// <summary>
        /// The name of the index
        /// </summary>
        [NotMapped]
        [Display(Name = "Index Name")]
        [MaxLength(200)]
        [JsonIgnore]
        public string IndexName
        {
            get
            {
                return Index?.IndexName;
            }
        }

        /// <summary>
        /// The ID of the DataType
        /// </summary>
        [NotMapped]
        [Display(Name = "Data Type Id")]
        [JsonIgnore]
        public int? DataTypeId
        {
            get
            {
                return Field?.Domain?.DataTypeId;
            }
        }

        /// <summary>
        /// The DataTypeName value for the DataType
        /// </summary>
        [NotMapped]
        [Display(Name = "Data Type Name")]
        [MaxLength(200)]
        [JsonIgnore]
        public string DataTypeName
        {
            get
            {
                return Field?.Domain?.DataType?.DataTypeName;
            }
        }

        /// <summary>
        /// The ID of the Field
        /// </summary>
        [Required]
        [Display(Name = "Field Id")]
        public int FieldId { get; set; }

        /// <summary>
        /// The name of the Field
        /// </summary>
        [NotMapped]
        [Display(Name = "Field Name")]
        [MaxLength(200)]
        [JsonIgnore]
        public string FieldName
        {
            get
            {
                return Field?.FieldName;
            }
        }

        /// <summary>
        /// The sequence number that determines the sort order of the current item within lists or collections
        /// </summary>
        [Required]
        [Display(Name = "Seq No")]
        public int SeqNo { get; set; }

        /// <summary>
        /// The associated <see cref="Index" /> object
        /// that is referenced using the <see cref="IndexId" /> property
        /// </summary>
        [JsonIgnore]
        public Index Index { get; set; }

        /// <summary>
        /// The associated <see cref="Field" /> object
        /// that is referenced using the <see cref="FieldId" /> property
        /// </summary>
        [JsonIgnore]
        public Field Field { get; set; }

        /// <summary>
        /// The set of child <see cref="LogicalBusinessRelationshipField" /> objects
        /// </summary>
        [JsonIgnore]
        public virtual ICollection<LogicalBusinessRelationshipField> LogicalBusinessRelationshipFields { get; set; }

        #endregion
    }
}
