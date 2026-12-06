/****************************
 * SubType.Auto.cs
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
    /// A specialised sub type of an entity
    /// </summary>
    [DataContract]
    [DebuggerDisplay("SubType: {SubTypeName}")]
    public partial class SubType
    {

        #region Constructors
        public SubType()
        {
            SubTypeRegistry = new SubTypeRegistry(this);
        }

        #endregion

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
        /// </summary>
        [DataMember]
        public string SubTypeName { get; set; }

        /// <summary>
        /// The sequence number that determines the sort order of the current item within lists or collections
        /// </summary>
        [DataMember]
        public int SubTypeSeqNo { get; set; }

        /// <summary>
        /// The set of child <see cref="SubTypeFieldFamily" /> objects
        /// </summary>
        [DataMember]
        public IList<SubTypeFieldFamily> SubTypeFieldFamilies => SubTypeRegistry.SubTypeFieldFamilies;

        #endregion

        #region Instance Methods

        /// <summary>
        /// Returns a string value to represent the SubType,
        /// in a format that is suitable for display within a user interface
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return SubTypeName;
        }

        /// <summary>
        /// Links the SubType to the parent Entity and recurses in order to link up child objects similarly
        /// </summary>
        /// <param name="entity"></param>
        public void Fixup(Entity entity)
        {
            Entity = entity;
            SubTypeRegistry.EntityRegistry = entity.EntityRegistry;
            foreach (SubTypeFieldFamily s in SubTypeFieldFamilies)
            {
                s.Fixup(this);
            }
        }

        #endregion

        #region Navigation Properties

        /// <summary>
        /// The registry that manages the child objects owned by the SubType
        /// </summary>
        internal SubTypeRegistry SubTypeRegistry { get; }

        /// <summary>
        /// The associated <see cref="Entity" /> object
        /// </summary>
        [JsonIgnore]
        public Entity Entity { get; private set; }

        #endregion
    }
}
