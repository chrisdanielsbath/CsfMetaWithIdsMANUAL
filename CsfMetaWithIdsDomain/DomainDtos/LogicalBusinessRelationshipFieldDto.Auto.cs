/****************************
 * LogicalBusinessRelationshipFieldDto.Auto.cs
 ****************************/
using System;
using System.Runtime.Serialization;

namespace CsfMetaWithIds.DomainDtos
{
    /// <summary>
    /// A field that appears within the logical business variant of a Relationship in order to support navigation between Entities
    /// </summary>
    [DataContract]
    public partial class LogicalBusinessRelationshipFieldDto
    {

        #region Instance Properties

        /// <summary>
        /// The name of the child Field
        /// </summary>
        [DataMember]
        public string ChildFieldName { get; set; }

        /// <summary>
        /// The name of the parent (Index) Field
        /// </summary>
        [DataMember]
        public string ParentFieldName { get; set; }

        #endregion
    }
}
