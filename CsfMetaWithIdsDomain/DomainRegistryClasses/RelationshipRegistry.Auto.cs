/****************************
 * RelationshipRegistry.Auto.cs
 ****************************/
using System.Collections.Immutable;
using System.Linq;
using CsfMetaWithIds.Collections;
using DomainModels = CsfMetaWithIds.Domain;

namespace CsfMetaWithIds.DomainRegistryClasses
{
    /// <summary>
    /// Registry to manage the object-valued children of a particular Relationship domain object
    /// </summary>
    internal partial class RelationshipRegistry
    {

        #region Instance Variables
        private readonly IndexedSet<DomainModels.RelationshipField> relationshipFields = new IndexedSet<DomainModels.RelationshipField>(r => r.ChildFieldName);
        private readonly IndexedSet<DomainModels.LogicalRelationshipField> logicalRelationshipFields = new IndexedSet<DomainModels.LogicalRelationshipField>(l => l.ChildFieldName);
        private readonly IndexedSet<DomainModels.LogicalBusinessRelationshipField> logicalBusinessRelationshipFields = new IndexedSet<DomainModels.LogicalBusinessRelationshipField>(l => l.ChildFieldName);
        private readonly IndexedSet<DomainModels.BusinessRelationshipField> businessRelationshipFields = new IndexedSet<DomainModels.BusinessRelationshipField>(b => b.ChildFieldName);

        #endregion

        #region Constructors
        internal RelationshipRegistry(DomainModels.Relationship relationship)
        {
            Relationship = relationship;
        }

        #endregion

        #region Instance Properties
        private DomainModels.Relationship Relationship { get; }
        internal ModelRegistry ModelRegistry { get; set; }
        internal IndexedSet<DomainModels.RelationshipField> RelationshipFields => relationshipFields;
        internal IndexedSet<DomainModels.LogicalRelationshipField> LogicalRelationshipFields => logicalRelationshipFields;
        internal IndexedSet<DomainModels.LogicalBusinessRelationshipField> LogicalBusinessRelationshipFields => logicalBusinessRelationshipFields;
        internal IndexedSet<DomainModels.BusinessRelationshipField> BusinessRelationshipFields => businessRelationshipFields;

        #endregion

        #region "Find one" methods
        internal DomainModels.RelationshipField FindRelationshipFieldByChildFieldName(string childFieldName)
        {
            if (RelationshipFields.ContainsKey(childFieldName))
            {
                return RelationshipFields.GetItem(childFieldName);
            }
            return null;
        }
        internal DomainModels.LogicalRelationshipField FindLogicalRelationshipFieldByChildFieldName(string childFieldName)
        {
            if (LogicalRelationshipFields.ContainsKey(childFieldName))
            {
                return LogicalRelationshipFields.GetItem(childFieldName);
            }
            return null;
        }
        internal DomainModels.LogicalBusinessRelationshipField FindLogicalBusinessRelationshipFieldByChildFieldName(string childFieldName)
        {
            if (LogicalBusinessRelationshipFields.ContainsKey(childFieldName))
            {
                return LogicalBusinessRelationshipFields.GetItem(childFieldName);
            }
            return null;
        }
        internal DomainModels.BusinessRelationshipField FindBusinessRelationshipFieldByChildFieldName(string childFieldName)
        {
            if (BusinessRelationshipFields.ContainsKey(childFieldName))
            {
                return BusinessRelationshipFields.GetItem(childFieldName);
            }
            return null;
        }

        #endregion
    }
}
