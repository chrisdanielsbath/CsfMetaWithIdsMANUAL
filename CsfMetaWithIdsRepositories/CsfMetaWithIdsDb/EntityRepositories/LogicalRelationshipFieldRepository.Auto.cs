/****************************
 * LogicalRelationshipFieldRepository.Auto.cs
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
    /// Repository class for the <see cref="DbEntities.LogicalRelationshipField" /> entity
    /// </summary>
    public partial class LogicalRelationshipFieldRepository
        : CsfMetaWithIdsDbRepository<DbEntities.LogicalRelationshipField>,
        ILogicalRelationshipFieldRepository
    {

        #region Constructors
        public LogicalRelationshipFieldRepository(CsfMetaWithIdsDbUnitOfWork dbUnitOfWork)
            : base (dbUnitOfWork)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately within each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified logicalRelationshipField
        /// </summary>
        /// <param name="logicalRelationshipField"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(DbEntities.LogicalRelationshipField logicalRelationshipField)
        {
            return new object[] { logicalRelationshipField.LogicalRelationshipFieldId };
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the logicalRelationshipField with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.LogicalRelationshipField, bool>> GetPrimaryKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.LogicalRelationshipFieldId == (int)keyValues[0]) && (e.LogicalRelationshipFieldId != default && e.LogicalRelationshipFieldId != default(int)));
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the specified logicalRelationshipField
        /// </summary>
        /// <param name="logicalRelationshipField"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.LogicalRelationshipField, bool>> GetPrimaryKeyPredicate(DbEntities.LogicalRelationshipField logicalRelationshipField)
        {
            return (e => 
                (e.LogicalRelationshipFieldId == logicalRelationshipField.LogicalRelationshipFieldId) && (e.LogicalRelationshipFieldId != default && e.LogicalRelationshipFieldId != default(int)));
        }

        /// <summary>
        /// Gets the logical key predicate that can be used to identify the specified logicalRelationshipField
        /// </summary>
        /// <param name="logicalRelationshipField"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.LogicalRelationshipField, bool>> GetLogicalKeyPredicate(DbEntities.LogicalRelationshipField logicalRelationshipField)
        {
            return (e => 
                (e.RelationshipId == logicalRelationshipField.RelationshipId) && 
                (e.ChildFieldId == logicalRelationshipField.ChildFieldId));
        }

        /// <summary>
        /// Gets the object array of business key values that can be used to identify the specified logicalRelationshipField
        /// </summary>
        /// <param name="logicalRelationshipField"></param>
        /// <returns></returns>
        protected override object[] GetBusinessKeyObjectArray(DbEntities.LogicalRelationshipField logicalRelationshipField)
        {
            return new object[] { logicalRelationshipField.ModelName, logicalRelationshipField.RelationshipName, logicalRelationshipField.ChildEntityName, logicalRelationshipField.ChildFieldName };
        }

        /// <summary>
        /// Gets the business key predicate that can be used to identify the logicalRelationshipField with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.LogicalRelationshipField, bool>> GetBusinessKeyPredicate(params object[] keyValues)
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
            DbEntities.LogicalRelationshipField from,
            DbEntities.LogicalRelationshipField to)
        {
            to.RelationshipId = from.RelationshipId;
            to.ChildFieldId = from.ChildFieldId;
            to.ParentLogicalIndexFieldId = from.ParentLogicalIndexFieldId;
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
            RichEntityIncludes.Add("ParentLogicalIndexField");
            RichEntityIncludes.Add("ParentLogicalIndexField.Field");
            RichEntityIncludes.Add("ParentLogicalIndexField.Index");
            RichEntityIncludes.Add("ParentLogicalIndexField.Index.Entity");
            RichEntityIncludes.Add("ParentLogicalIndexField.Index.Entity.Model");
            RichEntityIncludes.Add("ParentLogicalIndexField.Field.Entity");
            RichEntityIncludes.Add("ParentLogicalIndexField.Field.Entity.Model");
        }

        /// <summary>
        /// Returns a boolean reflecting whether the entity has references to child objects.  If it does, it will need special treatment
        /// </summary>
        /// <param name="logicalRelationshipField"></param>
        /// <returns></returns>
        protected override bool EntityHasReferencesToChildObjects(DbEntities.LogicalRelationshipField logicalRelationshipField)
        {
            return false;
        }

        /// <summary>
        /// Populates a sterilised copy of the entity - sterilised in the sense that references to child objects will have been removed
        /// </summary>
        /// <param name="logicalRelationshipField"></param>
        /// <param name="sterilisedEntity"></param>
        protected override void PopulateSterilisedEntity(
            DbEntities.LogicalRelationshipField logicalRelationshipField,
            out DbEntities.LogicalRelationshipField sterilisedEntity)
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
        public override bool PopulateMissingPrimaryKeyIfKnown(DbEntities.LogicalRelationshipField e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.LogicalRelationshipFieldId == default || e.LogicalRelationshipFieldId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int logicalRelationshipFieldId = GetLogicalRelationshipFieldIdByRelationshipIdChildFieldId(
                    e.RelationshipId,
                    e.ChildFieldId);

                // test whether the item has been found within the database
                if (logicalRelationshipFieldId != default && logicalRelationshipFieldId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.LogicalRelationshipFieldId = logicalRelationshipFieldId;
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
        public override async Task<bool> PopulateMissingPrimaryKeyIfKnownAsync(DbEntities.LogicalRelationshipField e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.LogicalRelationshipFieldId == default || e.LogicalRelationshipFieldId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int logicalRelationshipFieldId = await GetLogicalRelationshipFieldIdByRelationshipIdChildFieldIdAsync(
                    e.RelationshipId,
                    e.ChildFieldId);

                // test whether the item has been found within the database
                if (logicalRelationshipFieldId != default && logicalRelationshipFieldId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.LogicalRelationshipFieldId = logicalRelationshipFieldId;
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Populates foreign key fields using unique key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<DbEntities.LogicalRelationshipField> items)
        {
            foreach (DbEntities.LogicalRelationshipField item in items)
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
                if (item.ParentLogicalIndexField != null)
                {
                    if (item.ParentLogicalIndexField.LogicalIndexFieldId != default && item.ParentLogicalIndexField.LogicalIndexFieldId != default(int))
                    {
                        item.ParentLogicalIndexFieldId = item.ParentLogicalIndexField.LogicalIndexFieldId;
                    }
                }
            }
        }

        /// <summary>
        /// Copies unique key values to child objects
        /// </summary>
        /// <param name="items"></param>
        public override void CopyUniqueKeyValuesToChildren(IEnumerable<DbEntities.LogicalRelationshipField> items)
        {
            foreach (DbEntities.LogicalRelationshipField item in items)
            {
                // populate foreign key fields within child objects (if any)
            }
        }

        /// <summary>
        /// Gets a function that maps a logicalRelationshipField to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<DbEntities.LogicalRelationshipField, string> GetLogicalKeyFunction()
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
        public override Func<DbEntities.LogicalRelationshipField, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.LogicalRelationshipFieldId == default || e.LogicalRelationshipFieldId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from an entity to each object within a collection
        /// </summary>
        /// <param name="fromEntity">the entity from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            DbEntities.LogicalRelationshipField fromEntity,
            IEnumerable<DbEntities.LogicalRelationshipField> toObjects)
        {
            foreach (DbEntities.LogicalRelationshipField obj in toObjects)
            {
                // populate the primary key within the object
                obj.LogicalRelationshipFieldId = fromEntity.LogicalRelationshipFieldId;
            }
        }

        #endregion

        #region Methods that return Ids

        /// <summary>
        /// Gets the LogicalRelationshipFieldId of the unique LogicalRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public int GetLogicalRelationshipFieldIdByModelNameRelationshipNameChildEntityNameChildFieldName(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            return (Find(
                    logicalRelationshipField =>
                        (logicalRelationshipField.Relationship.Model.ModelName == modelName)
                        && (logicalRelationshipField.Relationship.RelationshipName == relationshipName)
                        && (logicalRelationshipField.Relationship.ChildEntity.EntityName == childEntityName)
                        && (logicalRelationshipField.ChildField.FieldName == childFieldName)))
                .Select(logicalRelationshipField => logicalRelationshipField.LogicalRelationshipFieldId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the LogicalRelationshipFieldId of the unique LogicalRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public async Task<int> GetLogicalRelationshipFieldIdByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            return (await FindAsync(
                    logicalRelationshipField =>
                        (logicalRelationshipField.Relationship.Model.ModelName == modelName)
                        && (logicalRelationshipField.Relationship.RelationshipName == relationshipName)
                        && (logicalRelationshipField.Relationship.ChildEntity.EntityName == childEntityName)
                        && (logicalRelationshipField.ChildField.FieldName == childFieldName)))
                .Select(logicalRelationshipField => logicalRelationshipField.LogicalRelationshipFieldId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the LogicalRelationshipFieldId of the unique LogicalRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public int GetLogicalRelationshipFieldIdByRelationshipIdChildFieldId(
            int relationshipId,
            int childFieldId)
        {
            return (Find(
                    logicalRelationshipField =>
                        (logicalRelationshipField.RelationshipId == relationshipId)
                        && (logicalRelationshipField.ChildFieldId == childFieldId)))
                .Select(logicalRelationshipField => logicalRelationshipField.LogicalRelationshipFieldId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the LogicalRelationshipFieldId of the unique LogicalRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public async Task<int> GetLogicalRelationshipFieldIdByRelationshipIdChildFieldIdAsync(
            int relationshipId,
            int childFieldId)
        {
            return (await FindAsync(
                    logicalRelationshipField =>
                        (logicalRelationshipField.RelationshipId == relationshipId)
                        && (logicalRelationshipField.ChildFieldId == childFieldId)))
                .Select(logicalRelationshipField => logicalRelationshipField.LogicalRelationshipFieldId)
                .FirstOrDefault();
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique LogicalRelationshipField that is identified by the specified LogicalRelationshipFieldId
        /// </summary>
        /// <param name="logicalRelationshipFieldId"></param>
        /// <returns></returns>
        public DbEntities.LogicalRelationshipField GetByLogicalRelationshipFieldId(int? logicalRelationshipFieldId)
        {
            return (Find (
                    logicalRelationshipField =>
                        (logicalRelationshipField.LogicalRelationshipFieldId == logicalRelationshipFieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique LogicalRelationshipField that is identified by the specified LogicalRelationshipFieldId
        /// </summary>
        /// <param name="logicalRelationshipFieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.LogicalRelationshipField> GetByLogicalRelationshipFieldIdAsync(int? logicalRelationshipFieldId)
        {
            return (await FindAsync (
                    logicalRelationshipField =>
                        (logicalRelationshipField.LogicalRelationshipFieldId == logicalRelationshipFieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich LogicalRelationshipField that is identified by the specified LogicalRelationshipFieldId
        /// </summary>
        /// <param name="logicalRelationshipFieldId"></param>
        /// <returns></returns>
        public DbEntities.LogicalRelationshipField GetRichEntityByLogicalRelationshipFieldId(int? logicalRelationshipFieldId)
        {
            return (Find(
                    logicalRelationshipField =>
                        (logicalRelationshipField.LogicalRelationshipFieldId == logicalRelationshipFieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich LogicalRelationshipField that is identified by the specified LogicalRelationshipFieldId
        /// </summary>
        /// <param name="logicalRelationshipFieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.LogicalRelationshipField> GetRichEntityByLogicalRelationshipFieldIdAsync(int? logicalRelationshipFieldId)
        {
            return (await FindAsync(
                    logicalRelationshipField =>
                        (logicalRelationshipField.LogicalRelationshipFieldId == logicalRelationshipFieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique LogicalRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public DbEntities.LogicalRelationshipField GetByModelNameRelationshipNameChildEntityNameChildFieldName(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            return (Find (
                    logicalRelationshipField =>
                        (logicalRelationshipField.Relationship.Model.ModelName == modelName)
                        && (logicalRelationshipField.Relationship.RelationshipName == relationshipName)
                        && (logicalRelationshipField.Relationship.ChildEntity.EntityName == childEntityName)
                        && (logicalRelationshipField.ChildField.FieldName == childFieldName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique LogicalRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public async Task<DbEntities.LogicalRelationshipField> GetByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            return (await FindAsync (
                    logicalRelationshipField =>
                        (logicalRelationshipField.Relationship.Model.ModelName == modelName)
                        && (logicalRelationshipField.Relationship.RelationshipName == relationshipName)
                        && (logicalRelationshipField.Relationship.ChildEntity.EntityName == childEntityName)
                        && (logicalRelationshipField.ChildField.FieldName == childFieldName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich LogicalRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public DbEntities.LogicalRelationshipField GetRichEntityByModelNameRelationshipNameChildEntityNameChildFieldName(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            return (Find(
                    logicalRelationshipField =>
                        (logicalRelationshipField.Relationship.Model.ModelName == modelName)
                        && (logicalRelationshipField.Relationship.RelationshipName == relationshipName)
                        && (logicalRelationshipField.Relationship.ChildEntity.EntityName == childEntityName)
                        && (logicalRelationshipField.ChildField.FieldName == childFieldName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich LogicalRelationshipField that is identified by the specified ModelName, RelationshipName, ChildEntityName, ChildFieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="relationshipName"></param>
        /// <param name="childEntityName"></param>
        /// <param name="childFieldName"></param>
        /// <returns></returns>
        public async Task<DbEntities.LogicalRelationshipField> GetRichEntityByModelNameRelationshipNameChildEntityNameChildFieldNameAsync(
            string modelName,
            string relationshipName,
            string childEntityName,
            string childFieldName)
        {
            return (await FindAsync(
                    logicalRelationshipField =>
                        (logicalRelationshipField.Relationship.Model.ModelName == modelName)
                        && (logicalRelationshipField.Relationship.RelationshipName == relationshipName)
                        && (logicalRelationshipField.Relationship.ChildEntity.EntityName == childEntityName)
                        && (logicalRelationshipField.ChildField.FieldName == childFieldName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique LogicalRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public DbEntities.LogicalRelationshipField GetByRelationshipIdChildFieldId(
            int? relationshipId,
            int? childFieldId)
        {
            return (Find (
                    logicalRelationshipField =>
                        (logicalRelationshipField.RelationshipId == relationshipId)
                        && (logicalRelationshipField.ChildFieldId == childFieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique LogicalRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.LogicalRelationshipField> GetByRelationshipIdChildFieldIdAsync(
            int? relationshipId,
            int? childFieldId)
        {
            return (await FindAsync (
                    logicalRelationshipField =>
                        (logicalRelationshipField.RelationshipId == relationshipId)
                        && (logicalRelationshipField.ChildFieldId == childFieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich LogicalRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public DbEntities.LogicalRelationshipField GetRichEntityByRelationshipIdChildFieldId(
            int? relationshipId,
            int? childFieldId)
        {
            return (Find(
                    logicalRelationshipField =>
                        (logicalRelationshipField.RelationshipId == relationshipId)
                        && (logicalRelationshipField.ChildFieldId == childFieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich LogicalRelationshipField that is identified by the specified RelationshipId, ChildFieldId
        /// </summary>
        /// <param name="relationshipId"></param>
        /// <param name="childFieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.LogicalRelationshipField> GetRichEntityByRelationshipIdChildFieldIdAsync(
            int? relationshipId,
            int? childFieldId)
        {
            return (await FindAsync(
                    logicalRelationshipField =>
                        (logicalRelationshipField.RelationshipId == relationshipId)
                        && (logicalRelationshipField.ChildFieldId == childFieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        #endregion
    }
}
