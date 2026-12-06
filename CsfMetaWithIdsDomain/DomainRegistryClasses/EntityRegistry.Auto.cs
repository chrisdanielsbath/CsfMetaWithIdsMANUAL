/****************************
 * EntityRegistry.Auto.cs
 ****************************/
using System.Collections.Immutable;
using System.Linq;
using CsfMetaWithIds.Collections;
using DomainModels = CsfMetaWithIds.Domain;

namespace CsfMetaWithIds.DomainRegistryClasses
{
    /// <summary>
    /// Registry to manage the object-valued children of a particular Entity domain object
    /// </summary>
    internal partial class EntityRegistry
    {

        #region Instance Variables
        private readonly IndexedSet<DomainModels.EntityIncludePath> includes = new IndexedSet<DomainModels.EntityIncludePath>(e => e.IncludePath);
        private readonly IndexedSet<DomainModels.FieldFamily> fieldFamilies = new IndexedSet<DomainModels.FieldFamily>(f => f.FieldFamilyName);
        private readonly IndexedSet<DomainModels.SubType> subTypes = new IndexedSet<DomainModels.SubType>(s => s.SubTypeName);
        private readonly IndexedSet<DomainModels.Field> fields = new IndexedSet<DomainModels.Field>(f => f.FieldName);
        private readonly IndexedSet<DomainModels.Index> indexes = new IndexedSet<DomainModels.Index>(i => i.IndexName);

        #endregion

        #region Constructors
        internal EntityRegistry(DomainModels.Entity entity)
        {
            Entity = entity;
        }

        #endregion

        #region Instance Properties
        private DomainModels.Entity Entity { get; }
        internal ModelRegistry ModelRegistry { get; set; }
        internal IndexedSet<DomainModels.EntityIncludePath> Includes => includes;
        internal IndexedSet<DomainModels.FieldFamily> FieldFamilies => fieldFamilies;
        internal IndexedSet<DomainModels.SubType> SubTypes => subTypes;
        internal IndexedSet<DomainModels.Field> Fields => fields;
        internal IndexedSet<DomainModels.Index> Indexes => indexes;

        #endregion

        #region "Find one" methods
        internal DomainModels.EntityIncludePath FindIncludeByIncludePath(string includePath)
        {
            if (Includes.ContainsKey(includePath))
            {
                return Includes.GetItem(includePath);
            }
            return null;
        }
        internal DomainModels.FieldFamily FindFieldFamilyByFieldFamilyName(string fieldFamilyName)
        {
            if (FieldFamilies.ContainsKey(fieldFamilyName))
            {
                return FieldFamilies.GetItem(fieldFamilyName);
            }
            return null;
        }
        internal DomainModels.SubType FindSubTypeBySubTypeName(string subTypeName)
        {
            if (SubTypes.ContainsKey(subTypeName))
            {
                return SubTypes.GetItem(subTypeName);
            }
            return null;
        }
        internal DomainModels.Field FindFieldByFieldName(string fieldName)
        {
            if (Fields.ContainsKey(fieldName))
            {
                return Fields.GetItem(fieldName);
            }
            return null;
        }
        internal DomainModels.Index FindIndexByIndexName(string indexName)
        {
            if (Indexes.ContainsKey(indexName))
            {
                return Indexes.GetItem(indexName);
            }
            return null;
        }

        #endregion

        #region "Get many" methods

        /// <summary>
        /// For BusinessIndexField.Field
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        internal IImmutableList<DomainModels.BusinessIndexField> GetBusinessIndexFieldsByFieldName(string fieldName)
        {
            ImmutableList<DomainModels.BusinessIndexField> result = Indexes
                .SelectMany(i => i.BusinessFields)
                .Where(b => b.FieldName == fieldName)
                .ToImmutableList();
            return result;
        }

        /// <summary>
        /// For Field.FieldFamily
        /// </summary>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        internal IImmutableList<DomainModels.Field> GetFieldsByFieldFamilyName(string fieldFamilyName)
        {
            ImmutableList<DomainModels.Field> result = Fields
                .Where(f => f.FieldFamilyName == fieldFamilyName)
                .ToImmutableList();
            return result;
        }

        /// <summary>
        /// For IndexField.Field
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        internal IImmutableList<DomainModels.IndexField> GetIndexFieldsByFieldName(string fieldName)
        {
            ImmutableList<DomainModels.IndexField> result = Indexes
                .SelectMany(i => i.IndexFields)
                .Where(i => i.FieldName == fieldName)
                .ToImmutableList();
            return result;
        }

        /// <summary>
        /// For LogicalBusinessIndexField.Field
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        internal IImmutableList<DomainModels.LogicalBusinessIndexField> GetLogicalBusinessIndexFieldsByFieldName(string fieldName)
        {
            ImmutableList<DomainModels.LogicalBusinessIndexField> result = Indexes
                .SelectMany(i => i.LogicalBusinessFields)
                .Where(l => l.FieldName == fieldName)
                .ToImmutableList();
            return result;
        }

        /// <summary>
        /// For LogicalIndexField.Field
        /// </summary>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        internal IImmutableList<DomainModels.LogicalIndexField> GetLogicalIndexFieldsByFieldName(string fieldName)
        {
            ImmutableList<DomainModels.LogicalIndexField> result = Indexes
                .SelectMany(i => i.LogicalIndexFields)
                .Where(l => l.FieldName == fieldName)
                .ToImmutableList();
            return result;
        }

        /// <summary>
        /// For SubTypeFieldFamily.FieldFamily
        /// </summary>
        /// <param name="fieldFamilyName"></param>
        /// <returns></returns>
        internal IImmutableList<DomainModels.SubTypeFieldFamily> GetFieldFamilyRefsByFieldFamilyName(string fieldFamilyName)
        {
            ImmutableList<DomainModels.SubTypeFieldFamily> result = SubTypes
                .SelectMany(s => s.SubTypeFieldFamilies)
                .Where(s => s.FieldFamilyName == fieldFamilyName)
                .ToImmutableList();
            return result;
        }

        #endregion
    }
}
