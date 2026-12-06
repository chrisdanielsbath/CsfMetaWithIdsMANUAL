/****************************
 * RelationshipRepository.Auto.cs
 ****************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using DbEntities = CsfMetaWithIds.CsfMetaWithIdsDb.Entities;
using CsfMetaWithIds.CsfMetaWithIdsDb.RepositoryInterfaces;

namespace CsfMetaWithIds.CsfMetaWithIdsDb.EntityRepositories
{
    /// <summary>
    /// Repository class for the <see cref="DbEntities.Relationship" /> entity
    /// </summary>
    public partial class RelationshipRepository
        : CsfMetaWithIdsDbRepository<DbEntities.Relationship>,
        IRelationshipRepository
    {

        #region Instance Properties
        protected IRelationshipFieldRepository RelationshipFieldRepository => DbUnitOfWork.RelationshipFields;
        protected ILogicalRelationshipFieldRepository LogicalRelationshipFieldRepository => DbUnitOfWork.LogicalRelationshipFields;
        protected ILogicalBusinessRelationshipFieldRepository LogicalBusinessRelationshipFieldRepository => DbUnitOfWork.LogicalBusinessRelationshipFields;
        protected IBusinessRelationshipFieldRepository BusinessRelationshipFieldRepository => DbUnitOfWork.BusinessRelationshipFields;

        #endregion

        #region Constructors
        public RelationshipRepository(CsfMetaWithIdsDbUnitOfWork dbUnitOfWork)
            : base (dbUnitOfWork)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately within each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified relationship
        /// </summary>
        /// <param name="relationship"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(DbEntities.Relationship relationship)
        {
            return new object[] { relationship.RelationshipId };
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the relationship with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.Relationship, bool>> GetPrimaryKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.RelationshipId == (int)keyValues[0]) && (e.RelationshipId != default && e.RelationshipId != default(int)));
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the specified relationship
        /// </summary>
        /// <param name="relationship"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.Relationship, bool>> GetPrimaryKeyPredicate(DbEntities.Relationship relationship)
        {
            return (e => 
                (e.RelationshipId == relationship.RelationshipId) && (e.RelationshipId != default && e.RelationshipId != default(int)));
        }

        /// <summary>
        /// Gets the logical key predicate that can be used to identify the specified relationship
        /// </summary>
        /// <param name="relationship"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.Relationship, bool>> GetLogicalKeyPredicate(DbEntities.Relationship relationship)
        {
            return (e => 
                (e.ModelId == relationship.ModelId) && 
                (e.RelationshipName == relationship.RelationshipName));
        }

        /// <summary>
        /// Gets the object array of business key values that can be used to identify the specified relationship
        /// </summary>
        /// <param name="relationship"></param>
        /// <returns></returns>
        protected override object[] GetBusinessKeyObjectArray(DbEntities.Relationship relationship)
        {
            return new object[] { relationship.ModelName, relationship.RelationshipName };
        }

        /// <summary>
        /// Gets the business key predicate that can be used to identify the relationship with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.Relationship, bool>> GetBusinessKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.ModelName == (string)keyValues[0]) && (e.ModelName != default && e.ModelName != "") && 
                (e.RelationshipName == (string)keyValues[1]) && (e.RelationshipName != default && e.RelationshipName != ""));
        }

        /// <summary>
        /// Copies non-primary key field values from one instance to another
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        protected override void CopyNonPkFields(
            DbEntities.Relationship from,
            DbEntities.Relationship to)
        {
            to.ModelId = from.ModelId;
            to.RelationshipName = from.RelationshipName;
            to.DbForeignKeyName = from.DbForeignKeyName;
            to.ChildCollectionName = from.ChildCollectionName;
            to.ChildItemName = from.ChildItemName;
            to.ChildPropertySeq = from.ChildPropertySeq;
            to.ChildPropertyDescription = from.ChildPropertyDescription;
            to.ChildVerbPhrase = from.ChildVerbPhrase;
            to.ChildQualifier = from.ChildQualifier;
            to.ChildEntityId = from.ChildEntityId;
            to.ParentPropertyName = from.ParentPropertyName;
            to.ParentPropertyDescription = from.ParentPropertyDescription;
            to.ParentPropertySeq = from.ParentPropertySeq;
            to.ParentVerbPhrase = from.ParentVerbPhrase;
            to.ParentQualifier = from.ParentQualifier;
            to.ParentEntityId = from.ParentEntityId;
            to.ParentIndexId = from.ParentIndexId;
            to.ChildFieldFamilyId = from.ChildFieldFamilyId;
            to.ParentFieldFamilyId = from.ParentFieldFamilyId;
            to.GrandparentQualifier = from.GrandparentQualifier;
            to.ConceptualRelationshipType = from.ConceptualRelationshipType;
            to.IsPropagating = from.IsPropagating;
            to.MinOccurrences = from.MinOccurrences;
            to.MaxOccurrences = from.MaxOccurrences;
            to.SelectorType = from.SelectorType;
            to.RelationshipType = from.RelationshipType;
            to.OutputExplicitXmlCollectionElement = from.OutputExplicitXmlCollectionElement;
        }

        /// <summary>
        /// Adds parent entities to the set of items to be returned by "Rich Entity" queries
        /// </summary>
        protected override void PopulateRichEntityIncludes()
        {
            // add the paths to included entities
            RichEntityIncludes.Add("Model");
            RichEntityIncludes.Add("ChildEntity");
            RichEntityIncludes.Add("ChildEntity.Model");
            RichEntityIncludes.Add("ParentEntity");
            RichEntityIncludes.Add("ParentEntity.Model");
            RichEntityIncludes.Add("ParentIndex");
            RichEntityIncludes.Add("ParentIndex.Entity");
            RichEntityIncludes.Add("ParentIndex.Entity.Model");
            RichEntityIncludes.Add("ChildFieldFamily");
            RichEntityIncludes.Add("ChildFieldFamily.Entity");
            RichEntityIncludes.Add("ChildFieldFamily.Entity.Model");
            RichEntityIncludes.Add("ParentFieldFamily");
            RichEntityIncludes.Add("ParentFieldFamily.Entity");
            RichEntityIncludes.Add("ParentFieldFamily.Entity.Model");
        }

        /// <summary>
        /// Returns a boolean reflecting whether the entity has references to child objects.  If it does, it will need special treatment
        /// </summary>
        /// <param name="relationship"></param>
        /// <returns></returns>
        protected override bool EntityHasReferencesToChildObjects(DbEntities.Relationship relationship)
        {
            return false;
        }

        /// <summary>
        /// Populates a sterilised copy of the entity - sterilised in the sense that references to child objects will have been removed
        /// </summary>
        /// <param name="relationship"></param>
        /// <param name="sterilisedEntity"></param>
        protected override void PopulateSterilisedEntity(
            DbEntities.Relationship relationship,
            out DbEntities.Relationship sterilisedEntity)
        {
            sterilisedEntity = null;
        }

        #endregion

        #region Methods that must be implemented separately within each concrete class

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="e"></param>
        /// <returns></returns>
        public override bool PopulateMissingPrimaryKeyIfKnown(DbEntities.Relationship e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.RelationshipId == default || e.RelationshipId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int relationshipId = GetRelationshipIdByModelIdRelationshipName(
                    e.ModelId,
                    e.RelationshipName);

                // test whether the item has been found within the database
                if (relationshipId != default && relationshipId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.RelationshipId = relationshipId;
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Populates missing primary key fields where the values to use can be deduced using the logical key
        /// </summary>
        /// <param name="e"></param>
        /// <returns></returns>
        public override async Task<bool> PopulateMissingPrimaryKeyIfKnownAsync(DbEntities.Relationship e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.RelationshipId == default || e.RelationshipId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int relationshipId = await GetRelationshipIdByModelIdRelationshipNameAsync(
                    e.ModelId,
                    e.RelationshipName);

                // test whether the item has been found within the database
                if (relationshipId != default && relationshipId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.RelationshipId = relationshipId;
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Populates foreign key fields using unique key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<DbEntities.Relationship> items)
        {
            foreach (DbEntities.Relationship item in items)
            {
                // populate foreign key fields
                if (item.Model != null)
                {
                    if (item.Model.ModelId != default && item.Model.ModelId != default(int))
                    {
                        item.ModelId = item.Model.ModelId;
                    }
                }
                if (item.ChildEntity != null)
                {
                    if (item.ChildEntity.EntityId != default && item.ChildEntity.EntityId != default(int))
                    {
                        item.ChildEntityId = item.ChildEntity.EntityId;
                    }
                }
                if (item.ParentEntity != null)
                {
                    if (item.ParentEntity.EntityId != default && item.ParentEntity.EntityId != default(int))
                    {
                        item.ParentEntityId = item.ParentEntity.EntityId;
                    }
                }
                if (item.ParentIndex != null)
                {
                    if (item.ParentIndex.IndexId != default && item.ParentIndex.IndexId != default(int))
                    {
                        item.ParentIndexId = item.ParentIndex.IndexId;
                    }
                }
                if (item.ChildFieldFamily != null)
                {
                    if (item.ChildFieldFamily.FieldFamilyId != default && item.ChildFieldFamily.FieldFamilyId != default(int))
                    {
                        item.ChildFieldFamilyId = item.ChildFieldFamily.FieldFamilyId;
                    }
                }
                if (item.ParentFieldFamily != null)
                {
                    if (item.ParentFieldFamily.FieldFamilyId != default && item.ParentFieldFamily.FieldFamilyId != default(int))
                    {
                        item.ParentFieldFamilyId = item.ParentFieldFamily.FieldFamilyId;
                    }
                }
            }
        }

        /// <summary>
        /// Copies unique key values to child objects
        /// </summary>
        /// <param name="items"></param>
        public override void CopyUniqueKeyValuesToChildren(IEnumerable<DbEntities.Relationship> items)
        {
            foreach (DbEntities.Relationship item in items)
            {
                // populate foreign key fields within child objects (if any)
                if (item.RelationshipFields != null)
                {
                    foreach (DbEntities.RelationshipField childItem in item.RelationshipFields)
                    {
                        if (item.RelationshipId != default && item.RelationshipId != default(int))
                        {
                            childItem.RelationshipId = item.RelationshipId;
                        }
                    }
                }
                if (item.LogicalRelationshipFields != null)
                {
                    foreach (DbEntities.LogicalRelationshipField childItem in item.LogicalRelationshipFields)
                    {
                        if (item.RelationshipId != default && item.RelationshipId != default(int))
                        {
                            childItem.RelationshipId = item.RelationshipId;
                        }
                    }
                }
                if (item.LogicalBusinessRelationshipFields != null)
                {
                    foreach (DbEntities.LogicalBusinessRelationshipField childItem in item.LogicalBusinessRelationshipFields)
                    {
                        if (item.RelationshipId != default && item.RelationshipId != default(int))
                        {
                            childItem.RelationshipId = item.RelationshipId;
                        }
                    }
                }
                if (item.BusinessRelationshipFields != null)
                {
                    foreach (DbEntities.BusinessRelationshipField childItem in item.BusinessRelationshipFields)
                    {
                        if (item.RelationshipId != default && item.RelationshipId != default(int))
                        {
                            childItem.RelationshipId = item.RelationshipId;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets a function that maps a relationship to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<DbEntities.Relationship, string> GetLogicalKeyFunction()
        {
            return (e => ""
                + e.ModelId.ToString() + "|"
                + (e.RelationshipName != null ? e.RelationshipName.ToString() + "|" : "<null>|")
            );
        }

        /// <summary>
        /// Gets a predicate that identifies items without a primary key
        /// </summary>
        /// <returns></returns>
        public override Func<DbEntities.Relationship, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.RelationshipId == default || e.RelationshipId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from an entity to each object within a collection
        /// </summary>
        /// <param name="fromEntity">the entity from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            DbEntities.Relationship fromEntity,
            IEnumerable<DbEntities.Relationship> toObjects)
        {
            foreach (DbEntities.Relationship obj in toObjects)
            {
                // populate the primary key within the object
                obj.RelationshipId = fromEntity.RelationshipId;
            }
        }

        #endregion

        #region Methods that return Ids

        /// <summary>
        /// Gets the RelationshipId of the unique Relationship that is identified by the specified ModelName, RelationshipName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        public int GetRelationshipIdByModelNameRelationshipName(
            string modelName,
            string relationshipName)
        {
            return (Find(
                    relationship =>
                        (relationship.Model.ModelName == modelName)
                        && (relationship.RelationshipName == relationshipName)))
                .Select(relationship => relationship.RelationshipId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the RelationshipId of the unique Relationship that is identified by the specified ModelName, RelationshipName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        public async Task<int> GetRelationshipIdByModelNameRelationshipNameAsync(
            string modelName,
            string relationshipName)
        {
            return (await FindAsync(
                    relationship =>
                        (relationship.Model.ModelName == modelName)
                        && (relationship.RelationshipName == relationshipName)))
                .Select(relationship => relationship.RelationshipId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the RelationshipId of the unique Relationship that is identified by the specified ModelId, RelationshipName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        public int GetRelationshipIdByModelIdRelationshipName(
            int modelId,
            string relationshipName)
        {
            return (Find(
                    relationship =>
                        (relationship.ModelId == modelId)
                        && (relationship.RelationshipName == relationshipName)))
                .Select(relationship => relationship.RelationshipId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the RelationshipId of the unique Relationship that is identified by the specified ModelId, RelationshipName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        public async Task<int> GetRelationshipIdByModelIdRelationshipNameAsync(
            int modelId,
            string relationshipName)
        {
            return (await FindAsync(
                    relationship =>
                        (relationship.ModelId == modelId)
                        && (relationship.RelationshipName == relationshipName)))
                .Select(relationship => relationship.RelationshipId)
                .FirstOrDefault();
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique Relationship that is identified by the specified RelationshipId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <returns></returns>
        public DbEntities.Relationship GetByRelationshipId(int? relationshipId)
        {
            return (Find (
                    relationship =>
                        (relationship.RelationshipId == relationshipId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Relationship that is identified by the specified RelationshipId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <returns></returns>
        public async Task<DbEntities.Relationship> GetByRelationshipIdAsync(int? relationshipId)
        {
            return (await FindAsync (
                    relationship =>
                        (relationship.RelationshipId == relationshipId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Relationship that is identified by the specified RelationshipId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <returns></returns>
        public DbEntities.Relationship GetRichEntityByRelationshipId(int? relationshipId)
        {
            return (Find(
                    relationship =>
                        (relationship.RelationshipId == relationshipId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Relationship that is identified by the specified RelationshipId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <returns></returns>
        public async Task<DbEntities.Relationship> GetRichEntityByRelationshipIdAsync(int? relationshipId)
        {
            return (await FindAsync(
                    relationship =>
                        (relationship.RelationshipId == relationshipId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Relationship that is identified by the specified ModelName, RelationshipName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        public DbEntities.Relationship GetByModelNameRelationshipName(
            string modelName,
            string relationshipName)
        {
            return (Find (
                    relationship =>
                        (relationship.Model.ModelName == modelName)
                        && (relationship.RelationshipName == relationshipName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Relationship that is identified by the specified ModelName, RelationshipName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        public async Task<DbEntities.Relationship> GetByModelNameRelationshipNameAsync(
            string modelName,
            string relationshipName)
        {
            return (await FindAsync (
                    relationship =>
                        (relationship.Model.ModelName == modelName)
                        && (relationship.RelationshipName == relationshipName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Relationship that is identified by the specified ModelName, RelationshipName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        public DbEntities.Relationship GetRichEntityByModelNameRelationshipName(
            string modelName,
            string relationshipName)
        {
            return (Find(
                    relationship =>
                        (relationship.Model.ModelName == modelName)
                        && (relationship.RelationshipName == relationshipName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Relationship that is identified by the specified ModelName, RelationshipName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        public async Task<DbEntities.Relationship> GetRichEntityByModelNameRelationshipNameAsync(
            string modelName,
            string relationshipName)
        {
            return (await FindAsync(
                    relationship =>
                        (relationship.Model.ModelName == modelName)
                        && (relationship.RelationshipName == relationshipName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Relationship that is identified by the specified ModelId, RelationshipName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        public DbEntities.Relationship GetByModelIdRelationshipName(
            int? modelId,
            string relationshipName)
        {
            return (Find (
                    relationship =>
                        (relationship.ModelId == modelId)
                        && (relationship.RelationshipName == relationshipName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Relationship that is identified by the specified ModelId, RelationshipName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        public async Task<DbEntities.Relationship> GetByModelIdRelationshipNameAsync(
            int? modelId,
            string relationshipName)
        {
            return (await FindAsync (
                    relationship =>
                        (relationship.ModelId == modelId)
                        && (relationship.RelationshipName == relationshipName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Relationship that is identified by the specified ModelId, RelationshipName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        public DbEntities.Relationship GetRichEntityByModelIdRelationshipName(
            int? modelId,
            string relationshipName)
        {
            return (Find(
                    relationship =>
                        (relationship.ModelId == modelId)
                        && (relationship.RelationshipName == relationshipName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich Relationship that is identified by the specified ModelId, RelationshipName
        /// </summary>
        /// <param name="modelId"></param>
        /// <param name="relationshipName"></param>
        /// <returns></returns>
        public async Task<DbEntities.Relationship> GetRichEntityByModelIdRelationshipNameAsync(
            int? modelId,
            string relationshipName)
        {
            return (await FindAsync(
                    relationship =>
                        (relationship.ModelId == modelId)
                        && (relationship.RelationshipName == relationshipName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        #endregion
    }
}
