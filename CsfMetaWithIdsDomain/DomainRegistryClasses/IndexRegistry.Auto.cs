/****************************
 * IndexRegistry.Auto.cs
 ****************************/
using System.Collections.Immutable;
using System.Linq;
using CsfMetaWithIds.Collections;
using DomainModels = CsfMetaWithIds.Domain;

namespace CsfMetaWithIds.DomainRegistryClasses
{
    /// <summary>
    /// Registry to manage the object-valued children of a particular Index domain object
    /// </summary>
    internal partial class IndexRegistry
    {

        #region Instance Variables
        private readonly IndexedSet<DomainModels.IndexField> indexFields = new IndexedSet<DomainModels.IndexField>(i => i.FieldName);
        private readonly IndexedSet<DomainModels.LogicalIndexField> logicalIndexFields = new IndexedSet<DomainModels.LogicalIndexField>(l => l.FieldName);
        private readonly IndexedSet<DomainModels.LogicalBusinessIndexField> logicalBusinessFields = new IndexedSet<DomainModels.LogicalBusinessIndexField>(l => l.FieldName);
        private readonly IndexedSet<DomainModels.BusinessIndexField> businessFields = new IndexedSet<DomainModels.BusinessIndexField>(b => b.FieldName);

        #endregion

        #region Constructors
        internal IndexRegistry(DomainModels.Index index)
        {
            Index = index;
        }

        #endregion

        #region Instance Properties
        private DomainModels.Index Index { get; }
        internal EntityRegistry EntityRegistry { get; set; }
        internal IndexedSet<DomainModels.IndexField> IndexFields => indexFields;
        internal IndexedSet<DomainModels.LogicalIndexField> LogicalIndexFields => logicalIndexFields;
        internal IndexedSet<DomainModels.LogicalBusinessIndexField> LogicalBusinessFields => logicalBusinessFields;
        internal IndexedSet<DomainModels.BusinessIndexField> BusinessFields => businessFields;

        #endregion

        #region "Find one" methods
        internal DomainModels.IndexField FindIndexFieldByFieldName(string fieldName)
        {
            if (IndexFields.ContainsKey(fieldName))
            {
                return IndexFields.GetItem(fieldName);
            }
            return null;
        }
        internal DomainModels.LogicalIndexField FindLogicalIndexFieldByFieldName(string fieldName)
        {
            if (LogicalIndexFields.ContainsKey(fieldName))
            {
                return LogicalIndexFields.GetItem(fieldName);
            }
            return null;
        }
        internal DomainModels.LogicalBusinessIndexField FindLogicalBusinessFieldByFieldName(string fieldName)
        {
            if (LogicalBusinessFields.ContainsKey(fieldName))
            {
                return LogicalBusinessFields.GetItem(fieldName);
            }
            return null;
        }
        internal DomainModels.BusinessIndexField FindBusinessFieldByFieldName(string fieldName)
        {
            if (BusinessFields.ContainsKey(fieldName))
            {
                return BusinessFields.GetItem(fieldName);
            }
            return null;
        }

        #endregion
    }
}
