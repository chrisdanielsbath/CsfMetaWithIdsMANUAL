/****************************
 * ModelDto.Auto.cs
 ****************************/
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

namespace CsfMetaWithIds.DomainDtos
{
    /// <summary>
    /// An abstract description of the concepts that are relevant to a subject area, comprising Entities, Fields, Relationships and other components
    /// </summary>
    [DataContract]
    public partial class ModelDto
    {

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
        [DataMember]
        public int? DefaultStringLength { get; set; }

        /// <summary>
        /// The set of child <see cref="DataTypeDto" /> objects
        /// </summary>
        [DataMember]
        public List<DataTypeDto> DataTypes { get; set; }

        /// <summary>
        /// The set of child <see cref="EnumerationDto" /> objects
        /// </summary>
        [DataMember]
        public List<EnumerationDto> Enumerations { get; set; }

        /// <summary>
        /// The set of child <see cref="DomainDto" /> objects
        /// </summary>
        [DataMember]
        public List<DomainDto> Domains { get; set; }

        /// <summary>
        /// The set of child <see cref="EntityDto" /> objects
        /// </summary>
        [DataMember]
        public List<EntityDto> Entities { get; set; }

        /// <summary>
        /// The set of child <see cref="RelationshipDto" /> objects
        /// </summary>
        [DataMember]
        public List<RelationshipDto> Relationships { get; set; }

        #endregion
    }
}
