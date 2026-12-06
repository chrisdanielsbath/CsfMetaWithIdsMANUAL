/****************************
 * Model.Auto.cs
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
    /// An abstract description of the concepts that are relevant to a subject area, comprising Entities, Fields, Relationships and other components
    /// </summary>
    [DebuggerDisplay("Model: {ModelName}")]
    public partial class Model
    {

        #region Instance Properties

        /// <summary>
        /// The ID of the Model
        /// </summary>
        [Display(Name = "Model Id")]
        public int ModelId { get; set; }

        /// <summary>
        /// The name of the model
        /// </summary>
        [Required]
        [Display(Name = "Model Name")]
        [MaxLength(200)]
        public string ModelName { get; set; }

        /// <summary>
        /// The purpose for which the model has been created.  This can be either a) to act as a Blueprint, b) to describe structures used for Persistence, c) to describe a Domain, or d) to describe a Presentation layer
        /// </summary>
        [Required]
        [Display(Name = "Model Purpose")]
        [MaxLength(200)]
        public string ModelPurpose { get; set; }

        /// <summary>
        /// The default length of a string
        /// </summary>
        [Display(Name = "Default String Length")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public int? DefaultStringLength { get; set; }

        /// <summary>
        /// The set of child <see cref="DataType" /> objects
        /// </summary>
        public virtual ICollection<DataType> DataTypes { get; set; }

        /// <summary>
        /// The set of child <see cref="Enumeration" /> objects
        /// </summary>
        public virtual ICollection<Enumeration> Enumerations { get; set; }

        /// <summary>
        /// The set of child <see cref="Domain" /> objects
        /// </summary>
        public virtual ICollection<Domain> Domains { get; set; }

        /// <summary>
        /// The set of child <see cref="Entity" /> objects
        /// </summary>
        public virtual ICollection<Entity> Entities { get; set; }

        /// <summary>
        /// The set of child <see cref="Relationship" /> objects
        /// </summary>
        public virtual ICollection<Relationship> Relationships { get; set; }

        #endregion
    }
}
