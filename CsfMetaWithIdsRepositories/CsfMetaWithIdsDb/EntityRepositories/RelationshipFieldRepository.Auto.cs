/****************************
 * RelationshipFieldRepository.Auto.cs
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
    /// Repository class for the <see cref="DbEntities.RelationshipField" /> entity
    /// </summary>
    public partial class RelationshipFieldRepository
        : CsfMetaWithIdsDbRepository<DbEntities.RelationshipField>,
        IRelationshipFieldRepository
    {

        #region Constructors
        public RelationshipFieldRepository(CsfMetaWithIdsDbUnitOfWork dbUnitOfWork)
            : base (dbUnitOfWork)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately within each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified relationshipField
        /// </summary>
        /// <param name="relationshipField"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(DbEntities.RelationshipField relationshipField)
        {
            return new object[] { relationshipField.RelationshipFieldId };
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the relationshipField with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.RelationshipField, bool>> GetPrimaryKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.RelationshipFieldId == (int)keyValues[0]) && (e.RelationshipFieldId != default && e.RelationshipFieldId != default(int)));
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the specified relationshipField
        /// </summary>
        /// <param name="relationshipField"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.RelationshipField, bool>> GetPrimaryKeyPredicate(DbEntities.RelationshipField relationshipField)
        {
            return (e => 
                (e.RelationshipFieldId == relationshipField.RelationshipFieldId) && (e.RelationshipFieldId != default && e.RelationshipFieldId != default(int)));
        }

        /// <summary>
        /// Gets the logical key predicate that can be used to identify the specified relationshipField
        /// </summary>
        /// <param name="relationshipField"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.RelationshipField, bool>> GetLogicalKeyPredicate(DbEntities.RelationshipField relationshipField)
        {
            return (e => 
                (e.RelationshipId == relationshipField.RelationshipId) && 
                (e.ChildFieldId == relationshipField.ChildFieldId));
        }

        /// <summary>
        /// Gets the object array of business key values that can be used to identify the specified relationshipField
        /// </summary>
        /// <param name="relationshipField"></param>
        /// <returns></returns>
        protected override object[] GetBusinessKeyObjectArray(DbEntities.RelationshipField relationshipField)
        {
            return new object[] { relationshipField.ModelName, relationshipField.RelationshipName, relationshipField.ChildEntityName, relationshipField.ChildFieldName };
        }

        /// <summary>
        /// Gets the business key predicate that can be used to identify the relationshipField with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.RelationshipField, bool>> GetBusinessKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.ModelName == (string)keyValues[0]) && (e.ModelName != default && e.ModelName != "") && 
                (e.RelationshipName == (string)keyValues[1]) && (e.RelationshipName != default && e.RelationshipName != "") && 
                (e.ChildEntityName == (string)keyValues[2]) && (e.ChildEntityName != default && e.ChildEntityName != "") && 
                (e.ChildFieldName == (string)keyValues[3]) && (e.ChildFieldName != default && e.ChildFieldName != ""));
        }

        /// <summary>
        /// Copies non-primary key field values from one instance to another
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        protected override void CopyNonPkFields(
            DbEntities.RelationshipField from,
            DbEntities.RelationshipField to)
        {
            to.RelationshipId = from.RelationshipId;
            to.ChildFieldId = from.ChildFieldId;
            to.ParentIndexFieldId = from.ParentIndexFieldId;
        }

        /// <summary>
        /// Adds parent entities to the set of items to be returned by "Rich Entity" queries
        /// </summary>
        protected override void PopulateRichEntityIncludes()
        {
            // add the paths to included entities
            RichEntityIncludes.Add("Relationship");
            RichEntityIncludes.Add("Relationship.Model");
            RichEntityIncludes.Add("Relationship.ChildEntity");
            RichEntityIncludes.Add("Relationship.ChildEntity.Model");
            RichEntityIncludes.Add("Relationship.ParentEntity");
            RichEntityIncludes.Add("Relationship.ParentEntity.Model");
            RichEntityIncludes.Add("Relationship.ParentIndex");
            RichEntityIncludes.Add("Relationship.ParentIndex.Entity");
            RichEntityIncludes.Add("Relationship.ParentIndex.Entity.Model");
            RichEntityIncludes.Add("ChildField");
            RichEntityIncludes.Add("ChildField.Entity");
            RichEntityIncludes.Add("ChildField.Entity.Model");
            RichEntityIncludes.Add("ParentIndexField");
            RichEntityIncludes.Add("ParentIndexField.Field");
            RichEntityIncludes.Add("ParentIndexField.Index");
            RichEntityIncludes.Add("ParentIndexField.Index.Entity");
            RichEntityIncludes.Add("ParentIndexField.Index.Entity.Model");
            RichEntityIncludes.Add("ParentIndexField.Field.Entity");
            RichEntityIncludes.Add("ParentIndexField.Field.Entity.Model");
        }

        /// <summary>
        /// Returns a boolean reflecting whether the entity has references to child objects.  If it does, it will need special treatment
        /// </summary>
        /// <param name="relationshipField"></param>
        /// <returns></returns>
        protected override bool EntityHasReferencesToChildObjects(DbEntities.RelationshipField relationshipField)
        {
            return false;
        }

        /// <summary>
        /// Populates a sterilised copy of the entity - sterilised in the sense that references to child objects will have been removed
        /// </summary>
        /// <param name="relationshipField"></param>
        /// <param name="sterilisedEntity"></param>
        protected override void PopulateSterilisedEntity(
            DbEntities.RelationshipField relationshipField,
            out DbEntities.RelationshipField sterilisedEntity)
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
        public override bool PopulateMissingPrimaryKeyIfKnown(DbEntities.RelationshipField e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.RelationshipFieldId == default || e.RelationshipFieldId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int relationshipFieldId = GetRelationshipFieldIdByRelationshipIdChildFieldId(
                    e.RelationshipId,
                    e.ChildFieldId);

                // test whether the item has been found within the database
                if (relationshipFieldId != default && relationshipFieldId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.RelationshipFieldId = relationshipFieldId;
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
        public override async Task<bool> PopulateMissingPrimaryKeyIfKnownAsync(DbEntities.RelationshipField e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.RelationshipFieldId == default || e.RelationshipFieldId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int relationshipFieldId = await GetRelationshipFieldIdByRelationshipIdChildFieldIdAsync(
                    e.RelationshipId,
                    e.ChildFieldId);

                // test whether the item has been found within the database
                if (relationshipFieldId != default && relationshipFieldId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.RelationshipFieldId = relationshipFieldId;
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Populates foreign key fields using unique key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<DbEntities.RelationshipField> items)
        {
            foreach (DbEntities.RelationshipField item in items)
            {
                // populate foreign key fields
                if (item.Relationship != null)
                {
                    if (item.Relationship.RelationshipId != default && item.Relationship.RelationshipId != default(int))
                    {
                        item.RelationshipId = item.Relationship.RelationshipId;
                    }
                }
                if (item.ChildField != null)
                {
                    if (item.ChildField.FieldId != default && item.ChildField.FieldId != default(int))
                    {
                        item.ChildFieldId = item.ChildField.FieldId;
                    }
                }
                if (item.ParentIndexField != null)
                {
                    if (item.ParentIndexField.IndexFieldId != default && item.ParentIndexField.IndexFieldId != default(int))
                    {
                        item.ParentIndexFieldId = item.ParentIndexField.IndexFieldId;
                    }
                }
            }
        }

        /// <summary>
        /// Copies unique key values to child objects
        /// </summary>
        /// <param name="items"></param>
        public override void CopyUniqueKeyValuesToChildren(IEnumerable<DbEntities.RelationshipField> items)
        {
            foreach (DbEntities.RelationshipField item in items)
            {
                // populate foreign key fields within child objects (if any)
            }
        }

        /// <summary>
        /// Gets a function that maps a relationshipField to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<DbEntities.RelationshipField, string> GetLogicalKeyFunction()
        {
            return (e => ""
                + e.RelationshipId.ToString() + "|"
                + e.ChildFieldId.ToString() + "|"
            );
        }

        /// <summary>
        /// Gets a predicate that identifies items without a primary key
        /// </summary>
        /// <returns></returns>
        public override Func<DbEntities.RelationshipField, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.RelationshipFieldId == default || e.RelationshipFieldId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from an entity to each object within a collection
        /// </summary>
        /// <param name="fromEntity">the entity from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            DbEntities.RelationshipField fromEntity,
            IEnumerable<DbEntities.RelationshipField> toObjects)
        {
            foreach (DbEntities.RelationshipField obj in toObjects)
            {
                // populate the primary key within the object
                obj.RelationshipFieldId = fromEntity.RelationshipFieldId;
            }
        }

        #endregion

        #region Methods that return Ids

        /// <summary>
        /// Gets the RelationshipFieldId of the unique RelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public int GetRelationshipFieldIdByModelNameRelationshipNameChildEntityNameChildFieldName(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            return (Find(
                    relationshipField =>
                        (relationshipField.Relationship.Model.ModelName == modelName)
                        && (relationshipField.Relationship.RelationshipName == relationshipName)
                        && (relationshipField.Relationship.ChildEntity.EntityName == childEntityName)
                        && (relationshipField.ChildField.FieldName == childFieldName)))
                .Select(relationshipField => relationshipField.RelationshipFieldId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the RelationshipFieldId of the unique RelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public async Task<int> GetRelationshipFieldIdByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            return (await FindAsync(
                    relationshipField =>
                        (relationshipField.Relationship.Model.ModelName == modelName)
                        && (relationshipField.Relationship.RelationshipName == relationshipName)
                        && (relationshipField.Relationship.ChildEntity.EntityName == childEntityName)
                        && (relationshipField.ChildField.FieldName == childFieldName)))
                .Select(relationshipField => relationshipField.RelationshipFieldId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the RelationshipFieldId of the unique RelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public int GetRelationshipFieldIdByRelationshipIdChildFieldId(
            int relationshipId,
            int childFieldId)
        {
            return (Find(
                    relationshipField =>
                        (relationshipField.RelationshipId == relationshipId)
                        && (relationshipField.ChildFieldId == childFieldId)))
                .Select(relationshipField => relationshipField.RelationshipFieldId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the RelationshipFieldId of the unique RelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public async Task<int> GetRelationshipFieldIdByRelationshipIdChildFieldIdAsync(
            int relationshipId,
            int childFieldId)
        {
            return (await FindAsync(
                    relationshipField =>
                        (relationshipField.RelationshipId == relationshipId)
                        && (relationshipField.ChildFieldId == childFieldId)))
                .Select(relationshipField => relationshipField.RelationshipFieldId)
                .FirstOrDefault();
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique RelationshipField that is identified by the specified RelationshipFieldId
        /// </summary>
        /// <param name="relationshipFieldId"></param>
        /// <returns></returns>
        public DbEntities.RelationshipField GetByRelationshipFieldId(int? relationshipFieldId)
        {
            return (Find (
                    relationshipField =>
                        (relationshipField.RelationshipFieldId == relationshipFieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique RelationshipField that is identified by the specified RelationshipFieldId
        /// </summary>
        /// <param name="relationshipFieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.RelationshipField> GetByRelationshipFieldIdAsync(int? relationshipFieldId)
        {
            return (await FindAsync (
                    relationshipField =>
                        (relationshipField.RelationshipFieldId == relationshipFieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich RelationshipField that is identified by the specified RelationshipFieldId
        /// </summary>
        /// <param name="relationshipFieldId"></param>
        /// <returns></returns>
        public DbEntities.RelationshipField GetRichEntityByRelationshipFieldId(int? relationshipFieldId)
        {
            return (Find(
                    relationshipField =>
                        (relationshipField.RelationshipFieldId == relationshipFieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich RelationshipField that is identified by the specified RelationshipFieldId
        /// </summary>
        /// <param name="relationshipFieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.RelationshipField> GetRichEntityByRelationshipFieldIdAsync(int? relationshipFieldId)
        {
            return (await FindAsync(
                    relationshipField =>
                        (relationshipField.RelationshipFieldId == relationshipFieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique RelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public DbEntities.RelationshipField GetByModelNameRelationshipNameChildEntityNameChildFieldName(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            return (Find (
                    relationshipField =>
                        (relationshipField.Relationship.Model.ModelName == modelName)
                        && (relationshipField.Relationship.RelationshipName == relationshipName)
                        && (relationshipField.Relationship.ChildEntity.EntityName == childEntityName)
                        && (relationshipField.ChildField.FieldName == childFieldName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique RelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public async Task<DbEntities.RelationshipField> GetByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            return (await FindAsync (
                    relationshipField =>
                        (relationshipField.Relationship.Model.ModelName == modelName)
                        && (relationshipField.Relationship.RelationshipName == relationshipName)
                        && (relationshipField.Relationship.ChildEntity.EntityName == childEntityName)
                        && (relationshipField.ChildField.FieldName == childFieldName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich RelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public DbEntities.RelationshipField GetRichEntityByModelNameRelationshipNameChildEntityNameChildFieldName(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            return (Find(
                    relationshipField =>
                        (relationshipField.Relationship.Model.ModelName == modelName)
                        && (relationshipField.Relationship.RelationshipName == relationshipName)
                        && (relationshipField.Relationship.ChildEntity.EntityName == childEntityName)
                        && (relationshipField.ChildField.FieldName == childFieldName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich RelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public async Task<DbEntities.RelationshipField> GetRichEntityByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            return (await FindAsync(
                    relationshipField =>
                        (relationshipField.Relationship.Model.ModelName == modelName)
                        && (relationshipField.Relationship.RelationshipName == relationshipName)
                        && (relationshipField.Relationship.ChildEntity.EntityName == childEntityName)
                        && (relationshipField.ChildField.FieldName == childFieldName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique RelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public DbEntities.RelationshipField GetByRelationshipIdChildFieldId(
            int? relationshipId,
            int? childFieldId)
        {
            return (Find (
                    relationshipField =>
                        (relationshipField.RelationshipId == relationshipId)
                        && (relationshipField.ChildFieldId == childFieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique RelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.RelationshipField> GetByRelationshipIdChildFieldIdAsync(
            int? relationshipId,
            int? childFieldId)
        {
            return (await FindAsync (
                    relationshipField =>
                        (relationshipField.RelationshipId == relationshipId)
                        && (relationshipField.ChildFieldId == childFieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich RelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public DbEntities.RelationshipField GetRichEntityByRelationshipIdChildFieldId(
            int? relationshipId,
            int? childFieldId)
        {
            return (Find(
                    relationshipField =>
                        (relationshipField.RelationshipId == relationshipId)
                        && (relationshipField.ChildFieldId == childFieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich RelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.RelationshipField> GetRichEntityByRelationshipIdChildFieldIdAsync(
            int? relationshipId,
            int? childFieldId)
        {
            return (await FindAsync(
                    relationshipField =>
                        (relationshipField.RelationshipId == relationshipId)
                        && (relationshipField.ChildFieldId == childFieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        #endregion
    }
}
