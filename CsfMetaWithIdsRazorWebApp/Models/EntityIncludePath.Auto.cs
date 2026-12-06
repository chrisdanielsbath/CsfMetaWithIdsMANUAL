/****************************
 * EntityIncludePath.Auto.cs
 ****************************/
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;
using CsfMetaWithIds.JsonConverters;
using CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models.Validators;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.RazorWebApp.Models
{
    /// <summary>
    /// A Linq expression, starting from the current entity, that defines an item to be hydrated when hydrating the current entity
    /// </summary>
    [JsonConverter(typeof(ScalarJsonConverter), "IncludePath")]
    public partial class EntityIncludePath
    {

        #region Static Methods

        /// <summary>
        /// Creates a new EntityIncludePath
        /// based on the value of the supplied string
        /// </summary>
        /// <param name="s">A string holding the IncludePath</param>
        /// <returns>the new EntityIncludePath</returns>
        public static EntityIncludePath Parse(string s)
        {
            if (string.IsNullOrWhiteSpace(s))
            {
                throw new ArgumentException("s cannot be null or empty", "s");
            }
            return new EntityIncludePath { IncludePath = s };
        }

        #endregion

        #region Instance Properties

        /// <summary>
        /// The ID of the Include Path
        /// </summary>
        [Display(Name = "Entity Include Path Id")]
        [JsonIgnore]
        public int? EntityIncludePathId { get; set; }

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
                return Entity?.ModelId;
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
                return Entity?.Model?.ModelName;
            }
        }

        /// <summary>
        /// The ID of the Entity
        /// </summary>
        [Required]
        [Display(Name = "Entity Id")]
        [EntityIncludePath_AkEntityIncludePathEntityIdIncludePath]
        [EntityIncludePath_FkEntityIncludePathEntityId]
        [JsonIgnore]
        public int? EntityId { get; set; }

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
                return Entity?.EntityName;
            }
        }

        /// <summary>
        /// The Linq expression, starting from the current entity, that defines an item to be hydrated when hydrating the current entity, starting with the string {x.} as a placeholder for the current entity
        /// </summary>
        [Required]
        [Display(Name = "Include Path")]
        [MaxLength(200)]
        [EntityIncludePath_AkEntityIncludePathEntityIdIncludePath]
        public string IncludePath { get; set; }

        /// <summary>
        /// The sequence number that determines the sort order of the current item within lists or collections
        /// </summary>
        [Required]
        [Display(Name = "Seq No")]
        [JsonIgnore]
        public int? SeqNo { get; set; }

        /// <summary>
        /// The associated <see cref="Entity" /> object
        /// that is referenced using the <see cref="EntityId" /> property
        /// </summary>
        [JsonIgnore]
        public Entity Entity { get; set; }

        /// <summary>
        /// Returns a string value to represent the unique identifier for the EntityIncludePath
        /// </summary>
        [NotMapped]
        [JsonIgnore]
        public string PkString
        {
            get
            {
                return 
                    EntityIncludePathId.ToString();
            }
        }

        /// <summary>
        /// Returns a string value to represent the EntityIncludePath,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        [NotMapped]
        [JsonIgnore]
        public string ValueString
        {
            get
            {
                return IncludePath;
            }
        }

        /// <summary>
        /// Returns a string value to represent the unique identifier for The associated <see cref="Entity" /> object
        /// that is referenced using the <see cref="EntityId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Entity")]
        [NotMapped]
        [EntityIncludePath_FkEntityIncludePathEntityId]
        [JsonIgnore]
        public string EntityKeyString
        {
            get
            {
                if ((EntityId == null))
                {
                    return "";
                }
                else
                {
                    return EntityId.ToString();
                }
            }
            set
            {
                if (value == null)
                {
                    EntityId = null;
                }
                else
                {
                    EntityId = (value == "" ? null : int.Parse(value));
                }
            }
        }

        /// <summary>
        /// Returns a string value to represent The associated <see cref="Entity" /> object
        /// that is referenced using the <see cref="EntityId" /> property
        /// </summary>
        [Required]
        [Display(Name = "Entity")]
        [NotMapped]
        [EntityIncludePath_FkEntityIncludePathEntityId]
        [JsonIgnore]
        public string EntityValueString
        {
            get
            {
                if (Entity == null)
                {
                    if (EntityKeyString != "")
                    {
                        return "Entity " + EntityKeyString;
                    }
                    else
                    {
                        return "";
                    }
                }
                else
                {
                    return Entity.ToString();
                }
            }
        }

        #endregion

        #region Instance Methods

        /// <summary>
        /// Returns a string value to represent the EntityIncludePath,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return IncludePath;
        }

        #endregion
    }
}
