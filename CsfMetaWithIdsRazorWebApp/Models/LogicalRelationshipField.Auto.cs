/****************************
 * LogicalRelationshipField.Auto.cs
 ****************************/
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models
{
    /// <summary>
    /// A field that appears within the logical variant of a Relationship in order to support navigation between Entities
    /// </summary>
    public partial class LogicalRelationshipField
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the LogicalRelationshipField
        /// </summary>
        [Display(Name = "Logical Relationship Field Id")]
        [JsonIgnore]
        public int? LogicalRelationshipFieldId { get; set; }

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
                return Relationship?.ModelId;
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
                return Relationship?.Model?.ModelName;
            }
        }

        /// <summary>
        /// The ID of the child Entity
        /// </summary>
        [NotMapped]
        [Display(Name = "Child Entity Id")]
        [JsonIgnore]
        public int? ChildEntityId
        {
            get
            {
                return Relationship?.ChildEntityId;
            }
        }

        /// <summary>
        /// The name of the child Entity
        /// </summary>
        [NotMapped]
        [Display(Name = "Child Entity Name")]
        [MaxLength(200)]
        [JsonIgnore]
        public string ChildEntityName
        {
            get
            {
                return Relationship?.ChildEntity?.EntityName;
            }
        }

        /// <summary>
        /// The ID of the parent entity
        /// </summary>
        [NotMapped]
        [Display(Name = "Parent Entity Id")]
        [JsonIgnore]
        public int? ParentEntityId
        {
            get
            {
                return Relationship?.ParentEntityId;
            }
        }

        /// <summary>
        /// The name of the parent entity
        /// </summary>
        [NotMapped]
        [Display(Name = "Parent Entity Name")]
        [MaxLength(200)]
        [JsonIgnore]
        public string ParentEntityName
        {
            get
            {
                return Relationship?.ParentEntity?.EntityName;
            }
        }

        /// <summary>
        /// The ID of the parent index
        /// </summary>
        [NotMapped]
        [Display(Name = "Parent Index Id")]
        [JsonIgnore]
        public int? ParentIndexId
        {
            get
            {
                return Relationship?.ParentIndexId;
            }
        }

        /// <summary>
        /// The name of the parent index
        /// </summary>
        [NotMapped]
        [Display(Name = "Parent Index Name")]
        [MaxLength(200)]
        [JsonIgnore]
        public string ParentIndexName
        {
            get
            {
                return Relationship?.ParentIndex?.IndexName;
            }
        }

        /// <summary>
        /// The ID of the Relationship
        /// </summary>
        [Required]
        [Display(Name = "Relationship Id")]
        [LogicalRelationshipField_AkLogicalRelationshipFieldRelationshipIdChildFieldId]
        [LogicalRelationshipField_FkLogicalRelationshipFieldRelationshipId]
        [JsonIgnore]
        public int? RelationshipId { get; set; }

        /// <summary>
        /// The name of the Relationship
        /// </summary>
        [NotMapped]
        [Display(Name = "Relationship Name")]
        [MaxLength(200)]
        [JsonIgnore]
        public string RelationshipName
        {
            get
            {
                return Relationship?.RelationshipName;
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
                return ChildField?.Domain?.DataTypeId;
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
                return ChildField?.Domain?.DataType?.DataTypeName;
            }
        }

        /// <summary>
        /// The ID of the child Field
        /// </summary>
        [Required]
        [Display(Name = "Child Field Id")]
        [LogicalRelationshipField_AkLogicalRelationshipFieldRelationshipIdChildFieldId]
        [LogicalRelationshipField_FkLogicalRelationshipFieldChildFieldId]
        [JsonIgnore]
        public int? ChildFieldId { get; set; }

        /// <summary>
        /// The name of the child Field
        /// </summary>
        [NotMapped]
        [Display(Name = "Child Field Name")]
        [MaxLength(200)]
        public string ChildFieldName
        {
            get
            {
                return ChildField?.FieldName;
            }
        }

        /// <summary>
        /// The ID of the parent Field
        /// </summary>
        [NotMapped]
        [Display(Name = "Parent Field Id")]
        [JsonIgnore]
        public int? ParentFieldId
        {
            get
            {
                return ParentLogicalIndexField?.FieldId;
            }
        }

        /// <summary>
        /// The name of the parent (Index) Field
        /// </summary>
        [NotMapped]
        [Display(Name = "Parent Field Name")]
        [MaxLength(200)]
        public string ParentFieldName
        {
            get
            {
                return ParentLogicalIndexField?.Field?.FieldName;
            }
        }

        /// <summary>
        /// The ID of the Parent LogicalIndexField
        /// </summary>
        [Required]
        [Display(Name = "Parent Logical Index Field Id")]
        [LogicalRelationshipField_FkLogicalRelationshipFieldParentLogicalIndexFieldId]
        [JsonIgnore]
        public int? ParentLogicalIndexFieldId { get; set; }

        /// <summary>
        /// The associated <see cref="Relationship" /> object
        /// that is referenced using the <see cref="RelationshipId" /> property
        /// </summary>
        [JsonIgnore]
        public Relationship Relationship { get; set; }

        /// <summary>
        /// The Child <see cref="Field" /> object
        /// that is referenced using the <see cref="ChildFieldId" /> property
        /// </summary>
        [JsonIgnore]
        public Field ChildField { get; set; }

        /// <summary>
        /// The Parent <see cref="LogicalIndexField" /> object
        /// that is referenced using the <see cref="ParentLogicalIndexFieldId" /> property
        /// </summary>
        [JsonIgnore]
        public LogicalIndexField ParentLogicalIndexField { get; set; }

        /// <summary>
        /// Returns a string value to represent the unique identifier for the LogicalRelationshipField
        /// </summary>
        [NotMapped]
        [JsonIgnore]
        public string PkString
        {
            get
            {
                return 
                    LogicalRelationshipFieldId.ToString();
            }
        }

        /// <summary>
        /// Returns a string value to represent the LogicalRelationshipField,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        [NotMapped]
        [JsonIgnore]
        public string ValueString
        {
            get
            {
                return ChildFieldName;
            }
        }

        /// <summary>
        /// Returns a string value to represent the unique identifier for The associated <see cref="Relationship" /> object
        /// that is referenced using the <see cref="RelationshipId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Relationship")]
        [NotMapped]
        [LogicalRelationshipField_FkLogicalRelationshipFieldRelationshipId]
        [JsonIgnore]
        public string RelationshipKeyString
        {
            get
            {
                if ((RelationshipId == null))
                {
                    return "";
                }
                else
                {
                    return RelationshipId.ToString();
                }
            }
            set
            {
                if (value == null)
                {
                    RelationshipId = null;
                }
                else
                {
                    RelationshipId = (value == "" ? null : int.Parse(value));
                }
            }
        }

        /// <summary>
        /// Returns a string value to represent the unique identifier for The Child <see cref="Field" /> object
        /// that is referenced using the <see cref="ChildFieldId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Child Field")]
        [NotMapped]
        [LogicalRelationshipField_FkLogicalRelationshipFieldChildFieldId]
        [JsonIgnore]
        public string ChildFieldKeyString
        {
            get
            {
                if ((ChildFieldId == null))
                {
                    return "";
                }
                else
                {
                    return ChildFieldId.ToString();
                }
            }
            set
            {
                if (value == null)
                {
                    ChildFieldId = null;
                }
                else
                {
                    ChildFieldId = (value == "" ? null : int.Parse(value));
                }
            }
        }

        /// <summary>
        /// Returns a string value to represent the unique identifier for The Parent <see cref="LogicalIndexField" /> object
        /// that is referenced using the <see cref="ParentLogicalIndexFieldId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Parent Logical Index Field")]
        [NotMapped]
        [LogicalRelationshipField_FkLogicalRelationshipFieldParentLogicalIndexFieldId]
        [JsonIgnore]
        public string ParentLogicalIndexFieldKeyString
        {
            get
            {
                if ((ParentLogicalIndexFieldId == null))
                {
                    return "";
                }
                else
                {
                    return ParentLogicalIndexFieldId.ToString();
                }
            }
            set
            {
                if (value == null)
                {
                    ParentLogicalIndexFieldId = null;
                }
                else
                {
                    ParentLogicalIndexFieldId = (value == "" ? null : int.Parse(value));
                }
            }
        }

        /// <summary>
        /// Returns a string value to represent The associated <see cref="Relationship" /> object
        /// that is referenced using the <see cref="RelationshipId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Relationship")]
        [NotMapped]
        [LogicalRelationshipField_FkLogicalRelationshipFieldRelationshipId]
        [JsonIgnore]
        public string RelationshipValueString
        {
            get
            {
                if (Relationship == null)
                {
                    if (RelationshipKeyString != "")
                    {
                        return "Relationship " + RelationshipKeyString;
                    }
                    else
                    {
                        return "";
                    }
                }
                else
                {
                    return Relationship.ToString();
                }
            }
        }

        /// <summary>
        /// Returns a string value to represent The Child <see cref="Field" /> object
        /// that is referenced using the <see cref="ChildFieldId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Child Field")]
        [NotMapped]
        [LogicalRelationshipField_FkLogicalRelationshipFieldChildFieldId]
        [JsonIgnore]
        public string ChildFieldValueString
        {
            get
            {
                if (ChildField == null)
                {
                    if (ChildFieldKeyString != "")
                    {
                        return "Field " + ChildFieldKeyString;
                    }
                    else
                    {
                        return "";
                    }
                }
                else
                {
                    return ChildField.ToString();
                }
            }
        }

        /// <summary>
        /// Returns a string value to represent The Parent <see cref="LogicalIndexField" /> object
        /// that is referenced using the <see cref="ParentLogicalIndexFieldId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Parent Logical Index Field")]
        [NotMapped]
        [LogicalRelationshipField_FkLogicalRelationshipFieldParentLogicalIndexFieldId]
        [JsonIgnore]
        public string ParentLogicalIndexFieldValueString
        {
            get
            {
                if (ParentLogicalIndexField == null)
                {
                    if (ParentLogicalIndexFieldKeyString != "")
                    {
                        return "LogicalIndexField " + ParentLogicalIndexFieldKeyString;
                    }
                    else
                    {
                        return "";
                    }
                }
                else
                {
                    return ParentLogicalIndexField.ToString();
                }
            }
        }

        #endregion

        #region Instance Methods

        /// <summary>
        /// Returns a string value to represent the LogicalRelationshipField,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return ChildFieldName;
        }

        #endregion
    }
}
