/****************************
 * ModelRegistry.Auto.cs
 ****************************/
using System.Collections.Immutable;
using System.Linq;
using CsfMetaWithIds.Collections;
using DomainModels = CsfMetaWithIds.Domain;

namespace CsfMetaWithIds.DomainRegistryClasses
{
    /// <summary>
    /// Registry to manage the object-valued children of a particular Model domain object
    /// </summary>
    internal partial class ModelRegistry
    {

        #region Instance Variables
        private readonly IndexedSet<DomainModels.DataType> dataTypes = new IndexedSet<DomainModels.DataType>(d => d.DataTypeName);
        private readonly IndexedSet<DomainModels.Enumeration> enumerations = new IndexedSet<DomainModels.Enumeration>(e => e.EnumerationName);
        private readonly IndexedSet<DomainModels.Domain> domains = new IndexedSet<DomainModels.Domain>(d => d.DomainName);
        private readonly IndexedSet<DomainModels.Entity> entities = new IndexedSet<DomainModels.Entity>(e => e.EntityName);
        private readonly IndexedSet<DomainModels.Relationship> relationships = new IndexedSet<DomainModels.Relationship>(r => r.RelationshipName);

        #endregion

        #region Constructors
        internal ModelRegistry(DomainModels.Model model)
        {
            Model = model;
        }

        #endregion

        #region Instance Properties
        private DomainModels.Model Model { get; }
        internal IndexedSet<DomainModels.DataType> DataTypes => dataTypes;
        internal IndexedSet<DomainModels.Enumeration> Enumerations => enumerations;
        internal IndexedSet<DomainModels.Domain> Domains => domains;
        internal IndexedSet<DomainModels.Entity> Entities => entities;
        internal IndexedSet<DomainModels.Relationship> Relationships => relationships;

        #endregion

        #region "Find one" methods
        internal DomainModels.DataType FindDataTypeByDataTypeName(string dataTypeName)
        {
            if (DataTypes.ContainsKey(dataTypeName))
            {
                return DataTypes.GetItem(dataTypeName);
            }
            return null;
        }
        internal DomainModels.Enumeration FindEnumerationByEnumerationName(string enumerationName)
        {
            if (Enumerations.ContainsKey(enumerationName))
            {
                return Enumerations.GetItem(enumerationName);
            }
            return null;
        }
        internal DomainModels.Domain FindDomainByDomainName(string domainName)
        {
            if (Domains.ContainsKey(domainName))
            {
                return Domains.GetItem(domainName);
            }
            return null;
        }
        internal DomainModels.Entity FindEntityByEntityName(string entityName)
        {
            if (Entities.ContainsKey(entityName))
            {
                return Entities.GetItem(entityName);
            }
            return null;
        }
        internal DomainModels.Relationship FindRelationshipByRelationshipName(string relationshipName)
        {
            if (Relationships.ContainsKey(relationshipName))
            {
                return Relationships.GetItem(relationshipName);
            }
            return null;
        }

        #endregion

        #region "Get many" methods

        /// <summary>
        /// For BusinessRelationshipField.ChildField
        /// </summary>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        internal IImmutableList<DomainModels.BusinessRelationshipField> GetBusinessRelationshipFieldsByChildEntityNameChildFieldName(
            string childEntityName,
            string childFieldName)
        {
            ImmutableList<DomainModels.BusinessRelationshipField> result = Relationships
                .Where(r => r.ChildEntityName == childEntityName)
                .SelectMany(r => r.BusinessRelationshipFields)
                .Where(b => b.ChildFieldName == childFieldName)
                .ToImmutableList();
            return result;
        }

        /// <summary>
        /// For BusinessRelationshipField.ParentBusinessIndexField
        /// </summary>
        /// <param name="parentEntityName"></param>
        /// <param name="parentIndexName"></param>
        /// <param name="parentFieldName"></param>
        /// <returns></returns>
        internal IImmutableList<DomainModels.BusinessRelationshipField> GetBusinessRelationshipFieldsByParentEntityNameParentIndexNameParentFieldName(
            string parentEntityName,
            string parentIndexName,
            string parentFieldName)
        {
            ImmutableList<DomainModels.BusinessRelationshipField> result = Relationships
                .Where(r => r.ParentEntityName == parentEntityName)
                .Where(r => r.ParentIndexName == parentIndexName)
                .SelectMany(r => r.BusinessRelationshipFields)
                .Where(b => b.ParentFieldName == parentFieldName)
                .ToImmutableList();
            return result;
        }

        /// <summary>
        /// For Domain.BasedOnDomain
        /// </summary>
        /// <param name="basedOnDomainName"></param>
        /// <returns></returns>
        internal IImmutableList<DomainModels.Domain> GetDerivedDomainsByBasedOnDomainName(string basedOnDomainName)
        {
            ImmutableList<DomainModels.Domain> result = Domains
                .Where(d => d.BasedOnDomainName == basedOnDomainName)
                .ToImmutableList();
            return result;
        }

        /// <summary>
        /// For Domain.DataType
        /// </summary>
        /// <param name="dataTypeName"></param>
        /// <returns></returns>
        internal IImmutableList<DomainModels.Domain> GetDomainsByDataTypeName(string dataTypeName)
        {
            ImmutableList<DomainModels.Domain> result = Domains
                .Where(d => d.DataTypeName == dataTypeName)
                .ToImmutableList();
            return result;
        }

        /// <summary>
        /// For Domain.Enumeration
        /// </summary>
        /// <param name="enumerationName"></param>
        /// <returns></returns>
        internal IImmutableList<DomainModels.Domain> GetDerivedDomainsByEnumerationName(string enumerationName)
        {
            ImmutableList<DomainModels.Domain> result = Domains
                .Where(d => d.EnumerationName == enumerationName)
                .ToImmutableList();
            return result;
        }

        /// <summary>
        /// For Enumeration.DataType
        /// </summary>
        /// <param name="dataTypeName"></param>
        /// <returns></returns>
        internal IImmutableList<DomainModels.Enumeration> GetEnumerationsByDataTypeName(string dataTypeName)
        {
            ImmutableList<DomainModels.Enumeration> result = Enumerations
                .Where(e => e.DataTypeName == dataTypeName)
                .ToImmutableList();
            return result;
        }

        /// <summary>
        /// For Field.Domain
        /// </summary>
        /// <param name="domainName"></param>
        /// <returns></returns>
        internal IImmutableList<DomainModels.Field> GetDerivedFieldsByDomainName(string domainName)
        {
            ImmutableList<DomainModels.Field> result = Entities
                .SelectMany(e => e.Fields)
                .Where(f => f.DomainName == domainName)
                .ToImmutableList();
            return result;
        }

        /// <summary>
        /// For LogicalBusinessRelationshipField.ChildField
        /// </summary>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        internal IImmutableList<DomainModels.LogicalBusinessRelationshipField> GetLogicalBusinessRelationshipFieldsByChildEntityNameChildFieldName(
            string childEntityName,
            string childFieldName)
        {
            ImmutableList<DomainModels.LogicalBusinessRelationshipField> result = Relationships
                .Where(r => r.ChildEntityName == childEntityName)
                .SelectMany(r => r.LogicalBusinessRelationshipFields)
                .Where(l => l.ChildFieldName == childFieldName)
                .ToImmutableList();
            return result;
        }

        /// <summary>
        /// For LogicalBusinessRelationshipField.ParentLogicalBusinessIndexField
        /// </summary>
        /// <param name="parentEntityName"></param>
        /// <param name="parentIndexName"></param>
        /// <param name="parentFieldName"></param>
        /// <returns></returns>
        internal IImmutableList<DomainModels.LogicalBusinessRelationshipField> GetLogicalBusinessRelationshipFieldsByParentEntityNameParentIndexNameParentFieldName(
            string parentEntityName,
            string parentIndexName,
            string parentFieldName)
        {
            ImmutableList<DomainModels.LogicalBusinessRelationshipField> result = Relationships
                .Where(r => r.ParentEntityName == parentEntityName)
                .Where(r => r.ParentIndexName == parentIndexName)
                .SelectMany(r => r.LogicalBusinessRelationshipFields)
                .Where(l => l.ParentFieldName == parentFieldName)
                .ToImmutableList();
            return result;
        }

        /// <summary>
        /// For LogicalRelationshipField.ChildField
        /// </summary>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        internal IImmutableList<DomainModels.LogicalRelationshipField> GetLogicalRelationshipFieldsByChildEntityNameChildFieldName(
            string childEntityName,
            string childFieldName)
        {
            ImmutableList<DomainModels.LogicalRelationshipField> result = Relationships
                .Where(r => r.ChildEntityName == childEntityName)
                .SelectMany(r => r.LogicalRelationshipFields)
                .Where(l => l.ChildFieldName == childFieldName)
                .ToImmutableList();
            return result;
        }

        /// <summary>
        /// For LogicalRelationshipField.ParentLogicalIndexField
        /// </summary>
        /// <param name="parentEntityName"></param>
        /// <param name="parentIndexName"></param>
        /// <param name="parentFieldName"></param>
        /// <returns></returns>
        internal IImmutableList<DomainModels.LogicalRelationshipField> GetLogicalRelationshipFieldsByParentEntityNameParentIndexNameParentFieldName(
            string parentEntityName,
            string parentIndexName,
            string parentFieldName)
        {
            ImmutableList<DomainModels.LogicalRelationshipField> result = Relationships
                .Where(r => r.ParentEntityName == parentEntityName)
                .Where(r => r.ParentIndexName == parentIndexName)
                .SelectMany(r => r.LogicalRelationshipFields)
                .Where(l => l.ParentFieldName == parentFieldName)
                .ToImmutableList();
            return result;
        }

        /// <summary>
        /// For Relationship.ChildEntity
        /// </summary>
        /// <param name="childEntityName"></param>
        /// <returns></returns>
        internal IImmutableList<DomainModels.Relationship> GetParentRelationshipsByChildEntityName(string childEntityName)
        {
            ImmutableList<DomainModels.Relationship> result = Relationships
                .Where(r => r.ChildEntityName == childEntityName)
                .ToImmutableList();
            return result;
        }

        /// <summary>
        /// For Relationship.ChildFieldFamily
        /// </summary>
        /// <param name="parentEntityName"></param>
        /// <param name="childFieldFamilyName"></param>
        /// <returns></returns>
        internal IImmutableList<DomainModels.Relationship> GetParentRelationshipsByParentEntityNameChildFieldFamilyName(
            string parentEntityName,
            string childFieldFamilyName)
        {
            ImmutableList<DomainModels.Relationship> result = Relationships
                .Where(r => r.ParentEntityName == parentEntityName)
                .Where(r => r.ChildFieldFamilyName == childFieldFamilyName)
                .ToImmutableList();
            return result;
        }

        /// <summary>
        /// For Relationship.ParentEntity
        /// </summary>
        /// <param name="parentEntityName"></param>
        /// <returns></returns>
        internal IImmutableList<DomainModels.Relationship> GetChildRelationshipsByParentEntityName(string parentEntityName)
        {
            ImmutableList<DomainModels.Relationship> result = Relationships
                .Where(r => r.ParentEntityName == parentEntityName)
                .ToImmutableList();
            return result;
        }

        /// <summary>
        /// For Relationship.ParentFieldFamily
        /// </summary>
        /// <param name="childEntityName"></param>
        /// <param name="parentFieldFamilyName"></param>
        /// <returns></returns>
        internal IImmutableList<DomainModels.Relationship> GetChildRelationshipsByChildEntityNameParentFieldFamilyName(
            string childEntityName,
            string parentFieldFamilyName)
        {
            ImmutableList<DomainModels.Relationship> result = Relationships
                .Where(r => r.ChildEntityName == childEntityName)
                .Where(r => r.ParentFieldFamilyName == parentFieldFamilyName)
                .ToImmutableList();
            return result;
        }

        /// <summary>
        /// For Relationship.ParentIndex
        /// </summary>
        /// <param name="parentEntityName"></param>
        /// <param name="parentIndexName"></param>
        /// <returns></returns>
        internal IImmutableList<DomainModels.Relationship> GetChildRelationshipsByParentEntityNameParentIndexName(
            string parentEntityName,
            string parentIndexName)
        {
            ImmutableList<DomainModels.Relationship> result = Relationships
                .Where(r => r.ParentEntityName == parentEntityName)
                .Where(r => r.ParentIndexName == parentIndexName)
                .ToImmutableList();
            return result;
        }

        /// <summary>
        /// For RelationshipField.ChildField
        /// </summary>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        internal IImmutableList<DomainModels.RelationshipField> GetRelationshipFieldsByChildEntityNameChildFieldName(
            string childEntityName,
            string childFieldName)
        {
            ImmutableList<DomainModels.RelationshipField> result = Relationships
                .Where(r => r.ChildEntityName == childEntityName)
                .SelectMany(r => r.RelationshipFields)
                .Where(r => r.ChildFieldName == childFieldName)
                .ToImmutableList();
            return result;
        }

        /// <summary>
        /// For RelationshipField.ParentIndexField
        /// </summary>
        /// <param name="parentEntityName"></param>
        /// <param name="parentIndexName"></param>
        /// <param name="parentFieldName"></param>
        /// <returns></returns>
        internal IImmutableList<DomainModels.RelationshipField> GetRelationshipFieldsByParentEntityNameParentIndexNameParentFieldName(
            string parentEntityName,
            string parentIndexName,
            string parentFieldName)
        {
            ImmutableList<DomainModels.RelationshipField> result = Relationships
                .Where(r => r.ParentEntityName == parentEntityName)
                .Where(r => r.ParentIndexName == parentIndexName)
                .SelectMany(r => r.RelationshipFields)
                .Where(r => r.ParentFieldName == parentFieldName)
                .ToImmutableList();
            return result;
        }

        #endregion
    }
}
