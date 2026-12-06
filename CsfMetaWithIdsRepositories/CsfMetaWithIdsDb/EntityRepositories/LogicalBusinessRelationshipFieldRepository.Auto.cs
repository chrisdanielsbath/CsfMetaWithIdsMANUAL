/****************************
 * LogicalBusinessRelationshipFieldRepository.Auto.cs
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
    /// Repository class for the <see cref="DbEntities.LogicalBusinessRelationshipField" /> entity
    /// </summary>
    public partial class LogicalBusinessRelationshipFieldRepository
        : CsfMetaWithIdsDbRepository<DbEntities.LogicalBusinessRelationshipField>,
        ILogicalBusinessRelationshipFieldRepository
    {

        #region Constructors
        public LogicalBusinessRelationshipFieldRepository(CsfMetaWithIdsDbUnitOfWork dbUnitOfWork)
            : base (dbUnitOfWork)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately within each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified logicalBusinessRelationshipField
        /// </summary>
        /// <param name="logicalBusinessRelationshipField"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(DbEntities.LogicalBusinessRelationshipField logicalBusinessRelationshipField)
        {
            return new object[] { logicalBusinessRelationshipField.LogicalBusinessRelationshipFieldId };
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the logicalBusinessRelationshipField with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.LogicalBusinessRelationshipField, bool>> GetPrimaryKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.LogicalBusinessRelationshipFieldId == (int)keyValues[0]) && (e.LogicalBusinessRelationshipFieldId != default && e.LogicalBusinessRelationshipFieldId != default(int)));
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the specified logicalBusinessRelationshipField
        /// </summary>
        /// <param name="logicalBusinessRelationshipField"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.LogicalBusinessRelationshipField, bool>> GetPrimaryKeyPredicate(DbEntities.LogicalBusinessRelationshipField logicalBusinessRelationshipField)
        {
            return (e => 
                (e.LogicalBusinessRelationshipFieldId == logicalBusinessRelationshipField.LogicalBusinessRelationshipFieldId) && (e.LogicalBusinessRelationshipFieldId != default && e.LogicalBusinessRelationshipFieldId != default(int)));
        }

        /// <summary>
        /// Gets the logical key predicate that can be used to identify the specified logicalBusinessRelationshipField
        /// </summary>
        /// <param name="logicalBusinessRelationshipField"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.LogicalBusinessRelationshipField, bool>> GetLogicalKeyPredicate(DbEntities.LogicalBusinessRelationshipField logicalBusinessRelationshipField)
        {
            return (e => 
                (e.RelationshipId == logicalBusinessRelationshipField.RelationshipId) && 
                (e.ChildFieldId == logicalBusinessRelationshipField.ChildFieldId));
        }

        /// <summary>
        /// Gets the object array of business key values that can be used to identify the specified logicalBusinessRelationshipField
        /// </summary>
        /// <param name="logicalBusinessRelationshipField"></param>
        /// <returns></returns>
        protected override object[] GetBusinessKeyObjectArray(DbEntities.LogicalBusinessRelationshipField logicalBusinessRelationshipField)
        {
            return new object[] { logicalBusinessRelationshipField.ModelName, logicalBusinessRelationshipField.RelationshipName, logicalBusinessRelationshipField.ChildEntityName, logicalBusinessRelationshipField.ChildFieldName };
        }

        /// <summary>
        /// Gets the business key predicate that can be used to identify the logicalBusinessRelationshipField with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.LogicalBusinessRelationshipField, bool>> GetBusinessKeyPredicate(params object[] keyValues)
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
            DbEntities.LogicalBusinessRelationshipField from,
            DbEntities.LogicalBusinessRelationshipField to)
        {
            to.RelationshipId = from.RelationshipId;
            to.ChildFieldId = from.ChildFieldId;
            to.ParentLogicalBusinessIndexFieldId = from.ParentLogicalBusinessIndexFieldId;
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
            RichEntityIncludes.Add("ParentLogicalBusinessIndexField");
            RichEntityIncludes.Add("ParentLogicalBusinessIndexField.Field");
            RichEntityIncludes.Add("ParentLogicalBusinessIndexField.Index");
            RichEntityIncludes.Add("ParentLogicalBusinessIndexField.Index.Entity");
            RichEntityIncludes.Add("ParentLogicalBusinessIndexField.Index.Entity.Model");
            RichEntityIncludes.Add("ParentLogicalBusinessIndexField.Field.Entity");
            RichEntityIncludes.Add("ParentLogicalBusinessIndexField.Field.Entity.Model");
        }

        /// <summary>
        /// Returns a boolean reflecting whether the entity has references to child objects.  If it does, it will need special treatment
        /// </summary>
        /// <param name="logicalBusinessRelationshipField"></param>
        /// <returns></returns>
        protected override bool EntityHasReferencesToChildObjects(DbEntities.LogicalBusinessRelationshipField logicalBusinessRelationshipField)
        {
            return false;
        }

        /// <summary>
        /// Populates a sterilised copy of the entity - sterilised in the sense that references to child objects will have been removed
        /// </summary>
        /// <param name="logicalBusinessRelationshipField"></param>
        /// <param name="sterilisedEntity"></param>
        protected override void PopulateSterilisedEntity(
            DbEntities.LogicalBusinessRelationshipField logicalBusinessRelationshipField,
            out DbEntities.LogicalBusinessRelationshipField sterilisedEntity)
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
        public override bool PopulateMissingPrimaryKeyIfKnown(DbEntities.LogicalBusinessRelationshipField e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.LogicalBusinessRelationshipFieldId == default || e.LogicalBusinessRelationshipFieldId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int logicalBusinessRelationshipFieldId = GetLogicalBusinessRelationshipFieldIdByRelationshipIdChildFieldId(
                    e.RelationshipId,
                    e.ChildFieldId);

                // test whether the item has been found within the database
                if (logicalBusinessRelationshipFieldId != default && logicalBusinessRelationshipFieldId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.LogicalBusinessRelationshipFieldId = logicalBusinessRelationshipFieldId;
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
        public override async Task<bool> PopulateMissingPrimaryKeyIfKnownAsync(DbEntities.LogicalBusinessRelationshipField e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.LogicalBusinessRelationshipFieldId == default || e.LogicalBusinessRelationshipFieldId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int logicalBusinessRelationshipFieldId = await GetLogicalBusinessRelationshipFieldIdByRelationshipIdChildFieldIdAsync(
                    e.RelationshipId,
                    e.ChildFieldId);

                // test whether the item has been found within the database
                if (logicalBusinessRelationshipFieldId != default && logicalBusinessRelationshipFieldId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.LogicalBusinessRelationshipFieldId = logicalBusinessRelationshipFieldId;
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Populates foreign key fields using unique key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<DbEntities.LogicalBusinessRelationshipField> items)
        {
            foreach (DbEntities.LogicalBusinessRelationshipField item in items)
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
                if (item.ParentLogicalBusinessIndexField != null)
                {
                    if (item.ParentLogicalBusinessIndexField.LogicalBusinessIndexFieldId != default && item.ParentLogicalBusinessIndexField.LogicalBusinessIndexFieldId != default(int))
                    {
                        item.ParentLogicalBusinessIndexFieldId = item.ParentLogicalBusinessIndexField.LogicalBusinessIndexFieldId;
                    }
                }
            }
        }

        /// <summary>
        /// Copies unique key values to child objects
        /// </summary>
        /// <param name="items"></param>
        public override void CopyUniqueKeyValuesToChildren(IEnumerable<DbEntities.LogicalBusinessRelationshipField> items)
        {
            foreach (DbEntities.LogicalBusinessRelationshipField item in items)
            {
                // populate foreign key fields within child objects (if any)
            }
        }

        /// <summary>
        /// Gets a function that maps a logicalBusinessRelationshipField to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<DbEntities.LogicalBusinessRelationshipField, string> GetLogicalKeyFunction()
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
        public override Func<DbEntities.LogicalBusinessRelationshipField, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.LogicalBusinessRelationshipFieldId == default || e.LogicalBusinessRelationshipFieldId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from an entity to each object within a collection
        /// </summary>
        /// <param name="fromEntity">the entity from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            DbEntities.LogicalBusinessRelationshipField fromEntity,
            IEnumerable<DbEntities.LogicalBusinessRelationshipField> toObjects)
        {
            foreach (DbEntities.LogicalBusinessRelationshipField obj in toObjects)
            {
                // populate the primary key within the object
                obj.LogicalBusinessRelationshipFieldId = fromEntity.LogicalBusinessRelationshipFieldId;
            }
        }

        #endregion

        #region Methods that return Ids

        /// <summary>
        /// Gets the LogicalBusinessRelationshipFieldId of the unique LogicalBusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public int GetLogicalBusinessRelationshipFieldIdByModelNameRelationshipNameChildEntityNameChildFieldName(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            return (Find(
                    logicalBusinessRelationshipField =>
                        (logicalBusinessRelationshipField.Relationship.Model.ModelName == modelName)
                        && (logicalBusinessRelationshipField.Relationship.RelationshipName == relationshipName)
                        && (logicalBusinessRelationshipField.Relationship.ChildEntity.EntityName == childEntityName)
                        && (logicalBusinessRelationshipField.ChildField.FieldName == childFieldName)))
                .Select(logicalBusinessRelationshipField => logicalBusinessRelationshipField.LogicalBusinessRelationshipFieldId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the LogicalBusinessRelationshipFieldId of the unique LogicalBusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public async Task<int> GetLogicalBusinessRelationshipFieldIdByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            return (await FindAsync(
                    logicalBusinessRelationshipField =>
                        (logicalBusinessRelationshipField.Relationship.Model.ModelName == modelName)
                        && (logicalBusinessRelationshipField.Relationship.RelationshipName == relationshipName)
                        && (logicalBusinessRelationshipField.Relationship.ChildEntity.EntityName == childEntityName)
                        && (logicalBusinessRelationshipField.ChildField.FieldName == childFieldName)))
                .Select(logicalBusinessRelationshipField => logicalBusinessRelationshipField.LogicalBusinessRelationshipFieldId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the LogicalBusinessRelationshipFieldId of the unique LogicalBusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public int GetLogicalBusinessRelationshipFieldIdByRelationshipIdChildFieldId(
            int relationshipId,
            int childFieldId)
        {
            return (Find(
                    logicalBusinessRelationshipField =>
                        (logicalBusinessRelationshipField.RelationshipId == relationshipId)
                        && (logicalBusinessRelationshipField.ChildFieldId == childFieldId)))
                .Select(logicalBusinessRelationshipField => logicalBusinessRelationshipField.LogicalBusinessRelationshipFieldId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the LogicalBusinessRelationshipFieldId of the unique LogicalBusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public async Task<int> GetLogicalBusinessRelationshipFieldIdByRelationshipIdChildFieldIdAsync(
            int relationshipId,
            int childFieldId)
        {
            return (await FindAsync(
                    logicalBusinessRelationshipField =>
                        (logicalBusinessRelationshipField.RelationshipId == relationshipId)
                        && (logicalBusinessRelationshipField.ChildFieldId == childFieldId)))
                .Select(logicalBusinessRelationshipField => logicalBusinessRelationshipField.LogicalBusinessRelationshipFieldId)
                .FirstOrDefault();
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique LogicalBusinessRelationshipField that is identified by the specified LogicalBusinessRelationshipFieldId
        /// </summary>
        /// <param name="logicalBusinessRelationshipFieldId"></param>
        /// <returns></returns>
        public DbEntities.LogicalBusinessRelationshipField GetByLogicalBusinessRelationshipFieldId(int? logicalBusinessRelationshipFieldId)
        {
            return (Find (
                    logicalBusinessRelationshipField =>
                        (logicalBusinessRelationshipField.LogicalBusinessRelationshipFieldId == logicalBusinessRelationshipFieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique LogicalBusinessRelationshipField that is identified by the specified LogicalBusinessRelationshipFieldId
        /// </summary>
        /// <param name="logicalBusinessRelationshipFieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.LogicalBusinessRelationshipField> GetByLogicalBusinessRelationshipFieldIdAsync(int? logicalBusinessRelationshipFieldId)
        {
            return (await FindAsync (
                    logicalBusinessRelationshipField =>
                        (logicalBusinessRelationshipField.LogicalBusinessRelationshipFieldId == logicalBusinessRelationshipFieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich LogicalBusinessRelationshipField that is identified by the specified LogicalBusinessRelationshipFieldId
        /// </summary>
        /// <param name="logicalBusinessRelationshipFieldId"></param>
        /// <returns></returns>
        public DbEntities.LogicalBusinessRelationshipField GetRichEntityByLogicalBusinessRelationshipFieldId(int? logicalBusinessRelationshipFieldId)
        {
            return (Find(
                    logicalBusinessRelationshipField =>
                        (logicalBusinessRelationshipField.LogicalBusinessRelationshipFieldId == logicalBusinessRelationshipFieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich LogicalBusinessRelationshipField that is identified by the specified LogicalBusinessRelationshipFieldId
        /// </summary>
        /// <param name="logicalBusinessRelationshipFieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.LogicalBusinessRelationshipField> GetRichEntityByLogicalBusinessRelationshipFieldIdAsync(int? logicalBusinessRelationshipFieldId)
        {
            return (await FindAsync(
                    logicalBusinessRelationshipField =>
                        (logicalBusinessRelationshipField.LogicalBusinessRelationshipFieldId == logicalBusinessRelationshipFieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique LogicalBusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public DbEntities.LogicalBusinessRelationshipField GetByModelNameRelationshipNameChildEntityNameChildFieldName(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            return (Find (
                    logicalBusinessRelationshipField =>
                        (logicalBusinessRelationshipField.Relationship.Model.ModelName == modelName)
                        && (logicalBusinessRelationshipField.Relationship.RelationshipName == relationshipName)
                        && (logicalBusinessRelationshipField.Relationship.ChildEntity.EntityName == childEntityName)
                        && (logicalBusinessRelationshipField.ChildField.FieldName == childFieldName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique LogicalBusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public async Task<DbEntities.LogicalBusinessRelationshipField> GetByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            return (await FindAsync (
                    logicalBusinessRelationshipField =>
                        (logicalBusinessRelationshipField.Relationship.Model.ModelName == modelName)
                        && (logicalBusinessRelationshipField.Relationship.RelationshipName == relationshipName)
                        && (logicalBusinessRelationshipField.Relationship.ChildEntity.EntityName == childEntityName)
                        && (logicalBusinessRelationshipField.ChildField.FieldName == childFieldName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich LogicalBusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public DbEntities.LogicalBusinessRelationshipField GetRichEntityByModelNameRelationshipNameChildEntityNameChildFieldName(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            return (Find(
                    logicalBusinessRelationshipField =>
                        (logicalBusinessRelationshipField.Relationship.Model.ModelName == modelName)
                        && (logicalBusinessRelationshipField.Relationship.RelationshipName == relationshipName)
                        && (logicalBusinessRelationshipField.Relationship.ChildEntity.EntityName == childEntityName)
                        && (logicalBusinessRelationshipField.ChildField.FieldName == childFieldName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich LogicalBusinessRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public async Task<DbEntities.LogicalBusinessRelationshipField> GetRichEntityByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            return (await FindAsync(
                    logicalBusinessRelationshipField =>
                        (logicalBusinessRelationshipField.Relationship.Model.ModelName == modelName)
                        && (logicalBusinessRelationshipField.Relationship.RelationshipName == relationshipName)
                        && (logicalBusinessRelationshipField.Relationship.ChildEntity.EntityName == childEntityName)
                        && (logicalBusinessRelationshipField.ChildField.FieldName == childFieldName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique LogicalBusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public DbEntities.LogicalBusinessRelationshipField GetByRelationshipIdChildFieldId(
            int? relationshipId,
            int? childFieldId)
        {
            return (Find (
                    logicalBusinessRelationshipField =>
                        (logicalBusinessRelationshipField.RelationshipId == relationshipId)
                        && (logicalBusinessRelationshipField.ChildFieldId == childFieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique LogicalBusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.LogicalBusinessRelationshipField> GetByRelationshipIdChildFieldIdAsync(
            int? relationshipId,
            int? childFieldId)
        {
            return (await FindAsync (
                    logicalBusinessRelationshipField =>
                        (logicalBusinessRelationshipField.RelationshipId == relationshipId)
                        && (logicalBusinessRelationshipField.ChildFieldId == childFieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich LogicalBusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public DbEntities.LogicalBusinessRelationshipField GetRichEntityByRelationshipIdChildFieldId(
            int? relationshipId,
            int? childFieldId)
        {
            return (Find(
                    logicalBusinessRelationshipField =>
                        (logicalBusinessRelationshipField.RelationshipId == relationshipId)
                        && (logicalBusinessRelationshipField.ChildFieldId == childFieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich LogicalBusinessRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.LogicalBusinessRelationshipField> GetRichEntityByRelationshipIdChildFieldIdAsync(
            int? relationshipId,
            int? childFieldId)
        {
            return (await FindAsync(
                    logicalBusinessRelationshipField =>
                        (logicalBusinessRelationshipField.RelationshipId == relationshipId)
                        && (logicalBusinessRelationshipField.ChildFieldId == childFieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        #endregion
    }
}
