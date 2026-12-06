/****************************
 * Model.Auto.cs
 ****************************/
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using CsfMetaWithIds.DomainRegistryClasses;

namespace CsfMetaWithIds.Domain
{
    /// <summary>
    /// An abstract description of the concepts that are relevant to a subject area, comprising Entities, Fields, Relationships and other components
    /// </summary>
    [DataContract]
    [DebuggerDisplay("Model: {ModelName}")]
    public partial class Model
    {

        #region Constructors
        public Model()
        {
            ModelRegistry = new ModelRegistry(this);
        }

        #endregion

        #region Instance Properties

        /// <summary>
        /// The name of the model
        /// </summary>
        [DataMember]
        public string ModelName { get; set; }

        /// <summary>
        /// The purpose for which the model has been created.  This can be either a) to act as a Blueprint, b) to describe structures used for Persistence, c) to describe a Domain, or d) to describe a Presentation layer
        /// </summary>
        [DataMember]
        public string ModelPurpose { get; set; }

        /// <summary>
        /// The default length of a string
        /// </summary>
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        [DataMember]
        public int? DefaultStringLength { get; set; }

        /// <summary>
        /// The set of child <see cref="DataType" /> objects
        /// </summary>
        [DataMember]
        public IList<DataType> DataTypes => ModelRegistry.DataTypes;

        /// <summary>
        /// The set of child <see cref="Enumeration" /> objects
        /// </summary>
        [DataMember]
        public IList<Enumeration> Enumerations => ModelRegistry.Enumerations;

        /// <summary>
        /// The set of child <see cref="Domain" /> objects
        /// </summary>
        [DataMember]
        public IList<Domain> Domains => ModelRegistry.Domains;

        /// <summary>
        /// The set of child <see cref="Entity" /> objects
        /// </summary>
        [DataMember]
        public IList<Entity> Entities => ModelRegistry.Entities;

        /// <summary>
        /// The set of child <see cref="Relationship" /> objects
        /// </summary>
        [DataMember]
        public IList<Relationship> Relationships => ModelRegistry.Relationships;

        #endregion

        #region Instance Methods

        /// <summary>
        /// Returns a string value to represent the Model,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return ModelName;
        }

        /// <summary>
        /// Links child objects to this Model and recurses in order to link up child objects similarly
        /// </summary>
        public void Fixup()
        {
            foreach (DataType d in DataTypes)
            {
                d.Fixup(this);
            }
            foreach (Enumeration e in Enumerations)
            {
                e.Fixup(this);
            }
            foreach (Domain d in Domains)
            {
                d.Fixup(this);
            }
            foreach (Entity e in Entities)
            {
                e.Fixup(this);
            }
            foreach (Relationship r in Relationships)
            {
                r.Fixup(this);
            }
        }

        #endregion

        #region Navigation Properties

        /// <summary>
        /// The registry that manages the child objects owned by the Model
        /// </summary>
        internal ModelRegistry ModelRegistry { get; }

        #endregion
    }
}
