/****************************
 * LogicalIndexFieldRepository.Auto.cs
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
    /// Repository class for the <see cref="DbEntities.LogicalIndexField" /> entity
    /// </summary>
    public partial class LogicalIndexFieldRepository
        : CsfMetaWithIdsDbRepository<DbEntities.LogicalIndexField>,
        ILogicalIndexFieldRepository
    {

        #region Constructors
        public LogicalIndexFieldRepository(CsfMetaWithIdsDbUnitOfWork dbUnitOfWork)
            : base (dbUnitOfWork)
        {
        }

        #endregion

        #region Protected methods that must be implemented separately within each concrete class

        /// <summary>
        /// Gets the object array of primary key values that can be used to identify the specified logicalIndexField
        /// </summary>
        /// <param name="logicalIndexField"></param>
        /// <returns></returns>
        protected override object[] GetPrimaryKeyObjectArray(DbEntities.LogicalIndexField logicalIndexField)
        {
            return new object[] { logicalIndexField.LogicalIndexFieldId };
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the logicalIndexField with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.LogicalIndexField, bool>> GetPrimaryKeyPredicate(params object[] keyValues)
        {
            return (e => 
                (e.LogicalIndexFieldId == (int)keyValues[0]) && (e.LogicalIndexFieldId != default && e.LogicalIndexFieldId != default(int)));
        }

        /// <summary>
        /// Gets the primary key predicate that can be used to identify the specified logicalIndexField
        /// </summary>
        /// <param name="logicalIndexField"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.LogicalIndexField, bool>> GetPrimaryKeyPredicate(DbEntities.LogicalIndexField logicalIndexField)
        {
            return (e => 
                (e.LogicalIndexFieldId == logicalIndexField.LogicalIndexFieldId) && (e.LogicalIndexFieldId != default && e.LogicalIndexFieldId != default(int)));
        }

        /// <summary>
        /// Gets the logical key predicate that can be used to identify the specified logicalIndexField
        /// </summary>
        /// <param name="logicalIndexField"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.LogicalIndexField, bool>> GetLogicalKeyPredicate(DbEntities.LogicalIndexField logicalIndexField)
        {
            return (e => 
                (e.IndexId == logicalIndexField.IndexId) && 
                (e.FieldId == logicalIndexField.FieldId));
        }

        /// <summary>
        /// Gets the object array of business key values that can be used to identify the specified logicalIndexField
        /// </summary>
        /// <param name="logicalIndexField"></param>
        /// <returns></returns>
        protected override object[] GetBusinessKeyObjectArray(DbEntities.LogicalIndexField logicalIndexField)
        {
            return new object[] { logicalIndexField.ModelName, logicalIndexField.EntityName, logicalIndexField.IndexName, logicalIndexField.FieldName };
        }

        /// <summary>
        /// Gets the business key predicate that can be used to identify the logicalIndexField with the specified key values
        /// </summary>
        /// <param name="keyValues"></param>
        /// <returns></returns>
        protected override Expression<Func<DbEntities.LogicalIndexField, bool>> GetBusinessKeyPredicate(params object[] keyValues)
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
            DbEntities.LogicalIndexField from,
            DbEntities.LogicalIndexField to)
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
        /// <param name="logicalIndexField"></param>
        /// <returns></returns>
        protected override bool EntityHasReferencesToChildObjects(DbEntities.LogicalIndexField logicalIndexField)
        {
            return false;
        }

        /// <summary>
        /// Populates a sterilised copy of the entity - sterilised in the sense that references to child objects will have been removed
        /// </summary>
        /// <param name="logicalIndexField"></param>
        /// <param name="sterilisedEntity"></param>
        protected override void PopulateSterilisedEntity(
            DbEntities.LogicalIndexField logicalIndexField,
            out DbEntities.LogicalIndexField sterilisedEntity)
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
        public override bool PopulateMissingPrimaryKeyIfKnown(DbEntities.LogicalIndexField e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.LogicalIndexFieldId == default || e.LogicalIndexFieldId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int logicalIndexFieldId = GetLogicalIndexFieldIdByIndexIdFieldId(
                    e.IndexId,
                    e.FieldId);

                // test whether the item has been found within the database
                if (logicalIndexFieldId != default && logicalIndexFieldId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.LogicalIndexFieldId = logicalIndexFieldId;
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
        public override async Task<bool> PopulateMissingPrimaryKeyIfKnownAsync(DbEntities.LogicalIndexField e)
        {
            bool result = false;

            // test whether primary key is already set
            if ((e.LogicalIndexFieldId == default || e.LogicalIndexFieldId == default(int)))
            {
                // primary key is not set - find the item within the database, using the logical key
                int logicalIndexFieldId = await GetLogicalIndexFieldIdByIndexIdFieldIdAsync(
                    e.IndexId,
                    e.FieldId);

                // test whether the item has been found within the database
                if (logicalIndexFieldId != default && logicalIndexFieldId != default(int))
                {
                    // item has been found in the database - so populate the primary key field
                    e.LogicalIndexFieldId = logicalIndexFieldId;
                    result = true;
                }
            }
            return result;
        }

        /// <summary>
        /// Populates foreign key fields using unique key values from parent objects
        /// </summary>
        /// <param name="items"></param>
        public override void PopulateForeignKeyValuesFromParents(IEnumerable<DbEntities.LogicalIndexField> items)
        {
            foreach (DbEntities.LogicalIndexField item in items)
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
        public override void CopyUniqueKeyValuesToChildren(IEnumerable<DbEntities.LogicalIndexField> items)
        {
            foreach (DbEntities.LogicalIndexField item in items)
            {
                // populate foreign key fields within child objects (if any)
                if (item.LogicalRelationshipFields != null)
                {
                    foreach (DbEntities.LogicalRelationshipField childItem in item.LogicalRelationshipFields)
                    {
                        if (item.LogicalIndexFieldId != default && item.LogicalIndexFieldId != default(int))
                        {
                            childItem.ParentLogicalIndexFieldId = item.LogicalIndexFieldId;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets a function that maps a logicalIndexField to a string representation of its logical key
        /// </summary>
        /// <returns></returns>
        public override Func<DbEntities.LogicalIndexField, string> GetLogicalKeyFunction()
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
        public override Func<DbEntities.LogicalIndexField, bool> GetMissingPrimaryKeyPredicate()
        {
            return (e => 
                (e.LogicalIndexFieldId == default || e.LogicalIndexFieldId == default(int)));
        }

        /// <summary>
        /// Copies primary key values from an entity to each object within a collection
        /// </summary>
        /// <param name="fromEntity">the entity from which to copy the primary key</param>
        /// <param name="toObjects">the set of objects in which to set the primary key</param>
        public override void CopyPrimaryKeyValuesFromEntityToObjects(
            DbEntities.LogicalIndexField fromEntity,
            IEnumerable<DbEntities.LogicalIndexField> toObjects)
        {
            foreach (DbEntities.LogicalIndexField obj in toObjects)
            {
                // populate the primary key within the object
                obj.LogicalIndexFieldId = fromEntity.LogicalIndexFieldId;
            }
        }

        #endregion

        #region Methods that return Ids

        /// <summary>
        /// Gets the LogicalIndexFieldId of the unique LogicalIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public int GetLogicalIndexFieldIdByModelNameEntityNameIndexNameFieldName(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            return (Find(
                    logicalIndexField =>
                        (logicalIndexField.Index.Entity.Model.ModelName == modelName)
                        && (logicalIndexField.Index.Entity.EntityName == entityName)
                        && (logicalIndexField.Index.IndexName == indexName)
                        && (logicalIndexField.Field.FieldName == fieldName)))
                .Select(logicalIndexField => logicalIndexField.LogicalIndexFieldId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the LogicalIndexFieldId of the unique LogicalIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public async Task<int> GetLogicalIndexFieldIdByModelNameEntityNameIndexNameFieldNameAsync(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            return (await FindAsync(
                    logicalIndexField =>
                        (logicalIndexField.Index.Entity.Model.ModelName == modelName)
                        && (logicalIndexField.Index.Entity.EntityName == entityName)
                        && (logicalIndexField.Index.IndexName == indexName)
                        && (logicalIndexField.Field.FieldName == fieldName)))
                .Select(logicalIndexField => logicalIndexField.LogicalIndexFieldId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the LogicalIndexFieldId of the unique LogicalIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public int GetLogicalIndexFieldIdByIndexIdFieldId(
            int indexId,
            int fieldId)
        {
            return (Find(
                    logicalIndexField =>
                        (logicalIndexField.IndexId == indexId)
                        && (logicalIndexField.FieldId == fieldId)))
                .Select(logicalIndexField => logicalIndexField.LogicalIndexFieldId)
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the LogicalIndexFieldId of the unique LogicalIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public async Task<int> GetLogicalIndexFieldIdByIndexIdFieldIdAsync(
            int indexId,
            int fieldId)
        {
            return (await FindAsync(
                    logicalIndexField =>
                        (logicalIndexField.IndexId == indexId)
                        && (logicalIndexField.FieldId == fieldId)))
                .Select(logicalIndexField => logicalIndexField.LogicalIndexFieldId)
                .FirstOrDefault();
        }

        #endregion

        #region Methods that find objects

        /// <summary>
        /// Gets the unique LogicalIndexField that is identified by the specified LogicalIndexFieldId
        /// </summary>
        /// <param name="logicalIndexFieldId"></param>
        /// <returns></returns>
        public DbEntities.LogicalIndexField GetByLogicalIndexFieldId(int? logicalIndexFieldId)
        {
            return (Find (
                    logicalIndexField =>
                        (logicalIndexField.LogicalIndexFieldId == logicalIndexFieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique LogicalIndexField that is identified by the specified LogicalIndexFieldId
        /// </summary>
        /// <param name="logicalIndexFieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.LogicalIndexField> GetByLogicalIndexFieldIdAsync(int? logicalIndexFieldId)
        {
            return (await FindAsync (
                    logicalIndexField =>
                        (logicalIndexField.LogicalIndexFieldId == logicalIndexFieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich LogicalIndexField that is identified by the specified LogicalIndexFieldId
        /// </summary>
        /// <param name="logicalIndexFieldId"></param>
        /// <returns></returns>
        public DbEntities.LogicalIndexField GetRichEntityByLogicalIndexFieldId(int? logicalIndexFieldId)
        {
            return (Find(
                    logicalIndexField =>
                        (logicalIndexField.LogicalIndexFieldId == logicalIndexFieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich LogicalIndexField that is identified by the specified LogicalIndexFieldId
        /// </summary>
        /// <param name="logicalIndexFieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.LogicalIndexField> GetRichEntityByLogicalIndexFieldIdAsync(int? logicalIndexFieldId)
        {
            return (await FindAsync(
                    logicalIndexField =>
                        (logicalIndexField.LogicalIndexFieldId == logicalIndexFieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique LogicalIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public DbEntities.LogicalIndexField GetByModelNameEntityNameIndexNameFieldName(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            return (Find (
                    logicalIndexField =>
                        (logicalIndexField.Index.Entity.Model.ModelName == modelName)
                        && (logicalIndexField.Index.Entity.EntityName == entityName)
                        && (logicalIndexField.Index.IndexName == indexName)
                        && (logicalIndexField.Field.FieldName == fieldName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique LogicalIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public async Task<DbEntities.LogicalIndexField> GetByModelNameEntityNameIndexNameFieldNameAsync(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            return (await FindAsync (
                    logicalIndexField =>
                        (logicalIndexField.Index.Entity.Model.ModelName == modelName)
                        && (logicalIndexField.Index.Entity.EntityName == entityName)
                        && (logicalIndexField.Index.IndexName == indexName)
                        && (logicalIndexField.Field.FieldName == fieldName)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich LogicalIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public DbEntities.LogicalIndexField GetRichEntityByModelNameEntityNameIndexNameFieldName(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            return (Find(
                    logicalIndexField =>
                        (logicalIndexField.Index.Entity.Model.ModelName == modelName)
                        && (logicalIndexField.Index.Entity.EntityName == entityName)
                        && (logicalIndexField.Index.IndexName == indexName)
                        && (logicalIndexField.Field.FieldName == fieldName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich LogicalIndexField that is identified by the specified ModelName, EntityName, IndexName, FieldName
        /// </summary>
        /// <param name="modelName"></param>
        /// <param name="entityName"></param>
        /// <param name="indexName"></param>
        /// <param name="fieldName"></param>
        /// <returns></returns>
        public async Task<DbEntities.LogicalIndexField> GetRichEntityByModelNameEntityNameIndexNameFieldNameAsync(
            string modelName,
            string entityName,
            string indexName,
            string fieldName)
        {
            return (await FindAsync(
                    logicalIndexField =>
                        (logicalIndexField.Index.Entity.Model.ModelName == modelName)
                        && (logicalIndexField.Index.Entity.EntityName == entityName)
                        && (logicalIndexField.Index.IndexName == indexName)
                        && (logicalIndexField.Field.FieldName == fieldName),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique LogicalIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public DbEntities.LogicalIndexField GetByIndexIdFieldId(
            int? indexId,
            int? fieldId)
        {
            return (Find (
                    logicalIndexField =>
                        (logicalIndexField.IndexId == indexId)
                        && (logicalIndexField.FieldId == fieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique LogicalIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.LogicalIndexField> GetByIndexIdFieldIdAsync(
            int? indexId,
            int? fieldId)
        {
            return (await FindAsync (
                    logicalIndexField =>
                        (logicalIndexField.IndexId == indexId)
                        && (logicalIndexField.FieldId == fieldId)))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich LogicalIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public DbEntities.LogicalIndexField GetRichEntityByIndexIdFieldId(
            int? indexId,
            int? fieldId)
        {
            return (Find(
                    logicalIndexField =>
                        (logicalIndexField.IndexId == indexId)
                        && (logicalIndexField.FieldId == fieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        /// <summary>
        /// Gets the unique Rich LogicalIndexField that is identified by the specified IndexId, FieldId
        /// </summary>
        /// <param name="indexId"></param>
        /// <param name="fieldId"></param>
        /// <returns></returns>
        public async Task<DbEntities.LogicalIndexField> GetRichEntityByIndexIdFieldIdAsync(
            int? indexId,
            int? fieldId)
        {
            return (await FindAsync(
                    logicalIndexField =>
                        (logicalIndexField.IndexId == indexId)
                        && (logicalIndexField.FieldId == fieldId),
                    RichEntityIncludes))
                .FirstOrDefault();
        }

        #endregion
    }
}
