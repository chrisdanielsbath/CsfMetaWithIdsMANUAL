/****************************
 * EntityIncludePath.Auto.cs
 ****************************/
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using Newtonsoft.Json;
using CsfMetaWithIds.JsonConverters;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.Entities
{
    /// <summary>
    /// A Linq expression, starting from the current entity, that defines an item to be hydrated when hydrating the current entity
    /// </summary>
    [JsonConverter(typeof(ScalarJsonConverter), "IncludePath")]
    [DebuggerDisplay("EntityIncludePath: {IncludePath}")]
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
        public int EntityIncludePathId { get; set; }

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
        [JsonIgnore]
        public int EntityId { get; set; }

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
        public string IncludePath { get; set; }

        /// <summary>
        /// The sequence number that determines the sort order of the current item within lists or collections
        /// </summary>
        [Required]
        [Display(Name = "Seq No")]
        public int SeqNo { get; set; }

        /// <summary>
        /// The associated <see cref="Entity" /> object
        /// that is referenced using the <see cref="EntityId" /> property
        /// </summary>
        [JsonIgnore]
        public Entity Entity { get; set; }

        #endregion
    }
}
