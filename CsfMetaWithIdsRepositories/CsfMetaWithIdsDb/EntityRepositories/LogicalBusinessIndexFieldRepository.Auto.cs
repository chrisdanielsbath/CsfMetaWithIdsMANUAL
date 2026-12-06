/****************************
 * LogicalBusinessIndexFieldRepository.Auto.cs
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
    /// Repository class for the <see cref="DbEntities.LogicalBusinessIndexField" /> entity
    /// </summary>
    public partial class LogicalBusinessIndexFieldRepository
        : CsfMetaWithIdsDbRepository<DbEntities.LogicalBusinessIndexField>,
        ILogicalBusinessIndexFieldRepository
    {

        #region Constructors
        public LogicalBusinessIndexFieldRepository(CsfMetaWithIdsDbUnitOfWork dbUnitOfWork)
            : base (dbUnitOfWork)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately within each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified logicalBusinessIndexField
        /// </summary>
        /// <param name="logicalBusinessIndexField"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(DbEntities.LogicalBusinessIndexField logicalBusinessIndexField)
        {
            return new object[] { logicalBusinessIndexField.LogicalBusinessIndexFieldId };
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the logicalBusinessIndexField with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.LogicalBusinessIndexField, bool>> GetPrimaryKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.LogicalBusinessIndexFieldId == (int)keyValues[0]) && (e.LogicalBusinessIndexFieldId != default && e.LogicalBusinessIndexFieldId != default(int)));
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the specified logicalBusinessIndexField
        /// </summary>
        /// <param name="logicalBusinessIndexField"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.LogicalBusinessIndexField, bool>> GetPrimaryKeyPredicate(DbEntities.LogicalBusinessIndexField logicalBusinessIndexField)
        {
            return (e => 
                (e.LogicalBusinessIndexFieldId == logicalBusinessIndexField.LogicalBusinessIndexFieldId) && (e.LogicalBusinessIndexFieldId != default && e.LogicalBusinessIndexFieldId != default(int)));
        }

        /// <summary>
        /// Gets the logical key predicate that can be used to identify the specified logicalBusinessIndexField
        /// </summary>
        /// <param name="logicalBusinessIndexField"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.LogicalBusinessIndexField, bool>> GetLogicalKeyPredicate(DbEntities.LogicalBusinessIndexField logicalBusinessIndexField)
        {
            return (e => 
                (e.IndexId == logicalBusinessIndexField.IndexId) && 
                (e.FieldId == logicalBusinessIndexField.FieldId));
        }

        /// <summary>
        /// Gets the object array of business key values that can be used to identify the specified logicalBusinessIndexField
        /// </summary>
        /// <param name="logicalBusinessIndexField"></param>
        /// <returns></returns>
        protected override object[] GetBusinessKeyObjectArray(DbEntities.LogicalBusinessIndexField logicalBusinessIndexField)
        {
            return new object[] { logicalBusinessIndexField.ModelName, logicalBusinessIndexField.EntityName, logicalBusinessIndexField.IndexName, logicalBusinessIndexField.FieldName };
        }

        /// <summary>
        /// Gets the business key predicate that can be used to identify the logicalBusinessIndexField with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.LogicalBusinessIndexField, bool>> GetBusinessKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.ModelName == (string)keyValues[0]) && (e.ModelName != default && e.ModelName != "") && 
                (e.EntityName == (string)keyValues[1]) && (e.EntityName != default && e.EntityName != "") && 
                (e.IndexName == (string)keyValues[2]) && (e.IndexName != default && e.IndexName != "") && 
                (e.FieldName == (string)keyValues[3]) && (e.FieldName != default && e.FieldName != ""));
        }

        /// <summary>
        /// Copies non-primary key field values from one instance to another
        /// </summary>
        /// <param name="from"></param>
        /// <param name="to"></param>
        protected override void CopyNonPkFields(
            DbEntities.LogicalBusinessIndexField from,
            DbEntities.LogicalBusinessIndexField to)
        {
            to.IndexId = from.IndexId;
            to.FieldId = from.FieldId;
            to.SeqNo = from.SeqNo;
        }

        /// <summary>
        /// Adds parent entities to the set of items to be returned by "Rich Entity" queries
        /// </summary>
        protected override void PopulateRichEntityIncludes()
        {
            // add the paths to included entities
            RichEntityIncludes.Add("Index");
            RichEntityIncludes.Add("Index.Entity");
            RichEntityIncludes.Add("Index.Entity.Model");
            RichEntityIncludes.Add("Field");
            RichEntityIncludes.Add("Field.Entity");
            RichEntityIncludes.Add("Field.Entity.Model");
        }

        /// <summary>
        /// Returns a boolean reflecting whether the entity has references to child objects.  If it does, it will need special treatment
        /// </summary>
        /// <param name="logicalBusinessIndexField"></param>
        /// <returns></returns>
        protected override bool EntityHasReferencesToChildObjects(DbEntities.LogicalBusinessIndexField logicalBusinessIndexField)
        {
            return false;
        }

        /// <summary>
        /// Populates a sterilised copy of the entity - sterilised in the sense that references to child objects will have been removed
        /// </summary>
        /// <param name="logicalBusinessIndexField"></param>
        /// <param name="sterilisedEntity"></param>
        protected override void PopulateSterilisedEntity(
            DbEntities.LogicalBusinessIndexField logicalBusinessIndexField,
            out DbEntities.LogicalBusinessIndexField sterilisedEntity)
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
        public override bool PopulateMissingPrimaryKeyIfKnown(DbEntities.LogicalBusinessIndexField e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.LogicalBusinessIndexFieldId == default || e.LogicalBusinessIndexFieldId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int logicalBusinessIndexFieldId = GetLogicalBusinessIndexFieldIdByIndexIdFieldId(
                    e.IndexId,
                    e.FieldId);

                // test whether the item has been found within the database
                if (logicalBusinessIndexFieldId != default && logicalBusinessIndexFieldId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.LogicalBusinessIndexFieldId = logicalBusinessIndexFieldId;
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
        public override async Task<bool> PopulateMissingPrimaryKeyIfKnownAsync(DbEntities.LogicalBusinessIndexField e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.LogicalBusinessIndexFieldId == default || e.LogicalBusinessIndexFieldId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int logicalBusinessIndexFieldId = await GetLogicalBusinessIndexFieldIdByIndexIdFieldIdAsync(
                    e.IndexId,
                    e.FieldId);

                // test whether the item has been found within the database
                if (logicalBusinessIndexFieldId != default && logicalBusinessIndexFieldId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.LogicalBusinessIndexFieldId = logicalBusinessIndexFieldId;
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Populates foreign key fields using unique key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<DbEntities.LogicalBusinessIndexField> items)
        {
            foreach (DbEntities.LogicalBusinessIndexField item in items)
            {
                // populate foreign key fields
                if (item.Index != null)
                {
                    if (item.Index.IndexId != default && item.Index.IndexId != default(int))
                    {
                        item.IndexId = item.Index.IndexId;
                    }
                }
                if (item.Field != null)
                {
                    if (item.Field.FieldId != default && item.Field.FieldId != default(int))
                    {
                        item.FieldId = item.Field.FieldId;
                    }
                }
            }
        }

        /// <summary>
        /// Copies unique key values to child objects
        /// </summary>
        /// <param name="items"></param>
        public override void CopyUniqueKeyValuesToChildren(IEnumerable<DbEntities.LogicalBusinessIndexField> items)
        {
            foreach (DbEntities.LogicalBusinessIndexField item in items)
            {
                // populate foreign key fields within child objects (if any)
                if (item.LogicalBusinessRelationshipFields != null)
                {
                    foreach (DbEntities.LogicalBusinessRelationshipField childItem in item.LogicalBusinessRelationshipFields)
                    {
                        if (item.LogicalBusinessIndexFieldId != default && item.LogicalBusinessIndexFieldId != default(int))
                        {
                            childItem.ParentLogicalBusinessIndexFieldId = item.LogicalBusinessIndexFieldId;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets a function that maps a logicalBusinessIndexField to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<DbEntities.LogicalBusinessIndexField, string> GetLogicalKeyFunction()
        {
            return (e => ""
                + e.IndexId.ToString() + "|"
                + e.FieldId.ToString() + "|"
            );
        }

        /// <summary>
        /// Gets a predicate that identifies items without a primary key
        /// </summary>
        /// <returns></returns>
        public override Func<DbEntities.LogicalBusinessIndexField, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.LogicalBusinessIndexFieldId == default || e.LogicalBusinessIndexFieldId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from an entity to each object within a collection
        /// </summary>
        /// <param name="fromEntity">the entity from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            DbEntities.LogicalBusinessIndexField fromEntity,
            IEnumerable<DbEntities.LogicalBusinessIndexField> toObjects)
        {
            foreach (DbEntities.LogicalBusinessIndexField obj in toObjects)
            {
                // populate the primary key within the object
                obj.LogicalBusinessIndexFieldId = fromEntity.LogicalBusinessIndexFieldId;
            }
        }

        #endregion

        #region Methods that return Ids

        /// <summary>
        /// Gets the LogicalBusinessIndexFieldId of the unique LogicalBusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public int GetLogicalBusinessIndexFieldIdByModelNameEntityNameIndexNameFieldName(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            return (Find(
                    logicalBusinessIndexField =>
                        (logicalBusinessIndexField.Index.Entity.Model.ModelName == modelName)
                        && (logicalBusinessIndexField.Index.Entity.EntityName == entityName)
                        && (logicalBusinessIndexField.Index.IndexName == indexName)
                        && (logicalBusinessIndexField.Field.FieldName == fieldName)))
                .Select(logicalBusinessIndexField => logicalBusinessIndexField.LogicalBusinessIndexFieldId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the LogicalBusinessIndexFieldId of the unique LogicalBusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public async Task<int> GetLogicalBusinessIndexFieldIdByModelNameEntityNameIndexNameFieldNameAsync(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            return (await FindAsync(
                    logicalBusinessIndexField =>
                        (logicalBusinessIndexField.Index.Entity.Model.ModelName == modelName)
                        && (logicalBusinessIndexField.Index.Entity.EntityName == entityName)
                        && (logicalBusinessIndexField.Index.IndexName == indexName)
                        && (logicalBusinessIndexField.Field.FieldName == fieldName)))
                .Select(logicalBusinessIndexField => logicalBusinessIndexField.LogicalBusinessIndexFieldId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the LogicalBusinessIndexFieldId of the unique LogicalBusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public int GetLogicalBusinessIndexFieldIdByIndexIdFieldId(
            int indexId,
            int fieldId)
        {
            return (Find(
                    logicalBusinessIndexField =>
                        (logicalBusinessIndexField.IndexId == indexId)
                        && (logicalBusinessIndexField.FieldId == fieldId)))
                .Select(logicalBusinessIndexField => logicalBusinessIndexField.LogicalBusinessIndexFieldId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the LogicalBusinessIndexFieldId of the unique LogicalBusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public async Task<int> GetLogicalBusinessIndexFieldIdByIndexIdFieldIdAsync(
            int indexId,
            int fieldId)
        {
            return (await FindAsync(
                    logicalBusinessIndexField =>
                        (logicalBusinessIndexField.IndexId == indexId)
                        && (logicalBusinessIndexField.FieldId == fieldId)))
                .Select(logicalBusinessIndexField => logicalBusinessIndexField.LogicalBusinessIndexFieldId)
                .FirstOrDefault();
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique LogicalBusinessIndexField that is identified by the specified LogicalBusinessIndexFieldId
        /// </summary>
        /// <param name="logicalBusinessIndexFieldId"></param>
        /// <returns></returns>
        public DbEntities.LogicalBusinessIndexField GetByLogicalBusinessIndexFieldId(int? logicalBusinessIndexFieldId)
        {
            return (Find (
                    logicalBusinessIndexField =>
                        (logicalBusinessIndexField.LogicalBusinessIndexFieldId == logicalBusinessIndexFieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique LogicalBusinessIndexField that is identified by the specified LogicalBusinessIndexFieldId
        /// </summary>
        /// <param name="logicalBusinessIndexFieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.LogicalBusinessIndexField> GetByLogicalBusinessIndexFieldIdAsync(int? logicalBusinessIndexFieldId)
        {
            return (await FindAsync (
                    logicalBusinessIndexField =>
                        (logicalBusinessIndexField.LogicalBusinessIndexFieldId == logicalBusinessIndexFieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich LogicalBusinessIndexField that is identified by the specified LogicalBusinessIndexFieldId
        /// </summary>
        /// <param name="logicalBusinessIndexFieldId"></param>
        /// <returns></returns>
        public DbEntities.LogicalBusinessIndexField GetRichEntityByLogicalBusinessIndexFieldId(int? logicalBusinessIndexFieldId)
        {
            return (Find(
                    logicalBusinessIndexField =>
                        (logicalBusinessIndexField.LogicalBusinessIndexFieldId == logicalBusinessIndexFieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich LogicalBusinessIndexField that is identified by the specified LogicalBusinessIndexFieldId
        /// </summary>
        /// <param name="logicalBusinessIndexFieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.LogicalBusinessIndexField> GetRichEntityByLogicalBusinessIndexFieldIdAsync(int? logicalBusinessIndexFieldId)
        {
            return (await FindAsync(
                    logicalBusinessIndexField =>
                        (logicalBusinessIndexField.LogicalBusinessIndexFieldId == logicalBusinessIndexFieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique LogicalBusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public DbEntities.LogicalBusinessIndexField GetByModelNameEntityNameIndexNameFieldName(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            return (Find (
                    logicalBusinessIndexField =>
                        (logicalBusinessIndexField.Index.Entity.Model.ModelName == modelName)
                        && (logicalBusinessIndexField.Index.Entity.EntityName == entityName)
                        && (logicalBusinessIndexField.Index.IndexName == indexName)
                        && (logicalBusinessIndexField.Field.FieldName == fieldName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique LogicalBusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public async Task<DbEntities.LogicalBusinessIndexField> GetByModelNameEntityNameIndexNameFieldNameAsync(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            return (await FindAsync (
                    logicalBusinessIndexField =>
                        (logicalBusinessIndexField.Index.Entity.Model.ModelName == modelName)
                        && (logicalBusinessIndexField.Index.Entity.EntityName == entityName)
                        && (logicalBusinessIndexField.Index.IndexName == indexName)
                        && (logicalBusinessIndexField.Field.FieldName == fieldName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich LogicalBusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public DbEntities.LogicalBusinessIndexField GetRichEntityByModelNameEntityNameIndexNameFieldName(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            return (Find(
                    logicalBusinessIndexField =>
                        (logicalBusinessIndexField.Index.Entity.Model.ModelName == modelName)
                        && (logicalBusinessIndexField.Index.Entity.EntityName == entityName)
                        && (logicalBusinessIndexField.Index.IndexName == indexName)
                        && (logicalBusinessIndexField.Field.FieldName == fieldName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich LogicalBusinessIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public async Task<DbEntities.LogicalBusinessIndexField> GetRichEntityByModelNameEntityNameIndexNameFieldNameAsync(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            return (await FindAsync(
                    logicalBusinessIndexField =>
                        (logicalBusinessIndexField.Index.Entity.Model.ModelName == modelName)
                        && (logicalBusinessIndexField.Index.Entity.EntityName == entityName)
                        && (logicalBusinessIndexField.Index.IndexName == indexName)
                        && (logicalBusinessIndexField.Field.FieldName == fieldName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique LogicalBusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public DbEntities.LogicalBusinessIndexField GetByIndexIdFieldId(
            int? indexId,
            int? fieldId)
        {
            return (Find (
                    logicalBusinessIndexField =>
                        (logicalBusinessIndexField.IndexId == indexId)
                        && (logicalBusinessIndexField.FieldId == fieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique LogicalBusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.LogicalBusinessIndexField> GetByIndexIdFieldIdAsync(
            int? indexId,
            int? fieldId)
        {
            return (await FindAsync (
                    logicalBusinessIndexField =>
                        (logicalBusinessIndexField.IndexId == indexId)
                        && (logicalBusinessIndexField.FieldId == fieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich LogicalBusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public DbEntities.LogicalBusinessIndexField GetRichEntityByIndexIdFieldId(
            int? indexId,
            int? fieldId)
        {
            return (Find(
                    logicalBusinessIndexField =>
                        (logicalBusinessIndexField.IndexId == indexId)
                        && (logicalBusinessIndexField.FieldId == fieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich LogicalBusinessIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.LogicalBusinessIndexField> GetRichEntityByIndexIdFieldIdAsync(
            int? indexId,
            int? fieldId)
        {
            return (await FindAsync(
                    logicalBusinessIndexField =>
                        (logicalBusinessIndexField.IndexId == indexId)
                        && (logicalBusinessIndexField.FieldId == fieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        #endregion
    }
}
